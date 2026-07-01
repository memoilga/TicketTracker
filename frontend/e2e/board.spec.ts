import { expect, test } from "@playwright/test";
import type { APIRequestContext } from "@playwright/test";

const mailpitBaseUrl = "http://localhost:8025";
const password = "Password123";

async function fetchVerificationToken(request: APIRequestContext, email: string): Promise<string> {
  for (let attempt = 0; attempt < 30; attempt += 1) {
    const listResponse = await request.get(`${mailpitBaseUrl}/api/v1/messages`);
    if (listResponse.ok()) {
      const list = await listResponse.json();
      const messages = Array.isArray(list.messages) ? list.messages : [];
      const match = messages.find((message: { ID: string; To?: { Address: string }[] }) =>
        (message.To ?? []).some((recipient) => recipient.Address.toLowerCase() === email.toLowerCase())
      );

      if (match) {
        const detailResponse = await request.get(`${mailpitBaseUrl}/api/v1/message/${match.ID}`);
        const detail = await detailResponse.json();
        const text: string = detail.Text ?? "";
        const tokenMatch = text.match(/token=([^\s"&]+)/);
        if (tokenMatch) {
          return tokenMatch[1];
        }
      }
    }

    await new Promise((resolve) => setTimeout(resolve, 1000));
  }

  throw new Error(`No verification email was captured for ${email}.`);
}

test("user can sign up, verify, log in, and drag a ticket that survives a refresh", async ({ page, request }) => {
  const email = `e2e-${Date.now()}@example.com`;

  await page.goto("/signup");
  await page.getByLabel("Email").fill(email);
  await page.getByLabel("Password", { exact: true }).fill(password);
  await page.getByLabel("Confirm password").fill(password);
  await page.getByRole("button", { name: "Sign up" }).click();
  await expect(page.getByText("Check your email")).toBeVisible();

  const token = await fetchVerificationToken(request, email);
  await page.goto(`/verify-email?token=${token}`);
  await expect(page.getByText("Email verified")).toBeVisible();

  await page.goto("/login");
  await page.getByLabel("Email").fill(email);
  await page.getByLabel("Password", { exact: true }).fill(password);
  await page.getByRole("button", { name: "Log in" }).click();
  await expect(page.getByRole("heading", { name: "Board" })).toBeVisible();

  const teamName = `Team-${Date.now()}`;
  await page.goto("/teams");
  await page.getByLabel("New team name").fill(teamName);
  await page.getByRole("button", { name: "Create team" }).click();
  await expect(page.getByText(teamName)).toBeVisible();

  await page.goto("/board");
  await page.getByLabel("Team").selectOption({ label: teamName });
  await page.getByRole("button", { name: "New ticket" }).click();
  const ticketTitle = `Ticket-${Date.now()}`;
  await page.getByLabel("Title").fill(ticketTitle);
  await page.getByLabel("Body").fill("Drag me across the board.");
  await page.getByRole("button", { name: "Create ticket" }).click();
  await expect(page.getByRole("button", { name: "Save changes" })).toBeVisible();
  await page.getByRole("button", { name: "Back to board" }).click();
  await expect(page.getByRole("heading", { name: "Board" })).toBeVisible();

  await expect(page.getByText(ticketTitle)).toBeVisible();

  const card = page.getByText(ticketTitle);
  const targetColumn = page.locator("section", { hasText: "In progress" });
  const cardBox = await card.boundingBox();
  const targetBox = await targetColumn.boundingBox();
  if (cardBox === null || targetBox === null) {
    throw new Error("Could not resolve drag coordinates.");
  }

  const targetX = targetBox.x + targetBox.width / 2;
  const targetY = targetBox.y + targetBox.height / 2;

  const patchResponse = page.waitForResponse(
    (response) => response.url().includes("/state") && response.request().method() === "PATCH"
  );

  await page.mouse.move(cardBox.x + cardBox.width / 2, cardBox.y + cardBox.height / 2);
  await page.mouse.down();
  await page.mouse.move(cardBox.x + cardBox.width / 2, cardBox.y + cardBox.height / 2 + 12, { steps: 5 });
  await page.mouse.move(targetX, targetY, { steps: 20 });
  await page.mouse.move(targetX, targetY + 4, { steps: 5 });
  await page.mouse.up();

  await expect(targetColumn.getByText(ticketTitle)).toBeVisible();
  await patchResponse;

  await page.reload();
  await page.getByLabel("Team").selectOption({ label: teamName });

  const inProgressColumn = page.locator("section", { hasText: "In progress" });
  await expect(inProgressColumn.getByText(ticketTitle)).toBeVisible();
});
