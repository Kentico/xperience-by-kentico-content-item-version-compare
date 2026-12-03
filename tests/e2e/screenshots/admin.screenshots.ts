import { test } from "@playwright/test";
import { AdminShellPage } from "../admin/adminShellPage";
import { capture } from "../shared/screenshot";

// README screenshots of this repository's administration UI, starting signed in.
//
// The comparison itself opens from a content item that has at least two stored versions, which
// this sample site does not create, so there is nothing to drive here yet. Add a page object for
// the comparison and capture it once the sample seeds versioned content.
test("administration shell", async ({ page }) => {
  const shell = new AdminShellPage(page);

  await shell.goto();
  await shell.expectSignedIn();

  await capture(page, "admin-shell", { cropHeight: 400 });
});
