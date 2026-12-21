using System.Diagnostics;
using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace Bison.PlaywrightTests;

[TestFixture]
public class EndToEndTests : PageTest
{

    private Process _serverProcess;

    [SetUp]
    public async Task Init()
    {
        // Custom utility class - not part of Playwright
        _serverProcess = await EndToEndUtil.StartServer();
    }


    [TearDown]
    public void Cleanup()
    {
        _serverProcess.Kill(entireProcessTree: true);
        _serverProcess.Dispose();
    }

    [Test]
    [Ignore("Process cannot access database because it is being used by another process (windows)")]
    public async Task UserCanCreateObservationWithCorrectAuthor()
    {
        await Page.GotoAsync("http://localhost:5273");

        // Expect that the My Observations link is not visible before login
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "My Observations" })).Not.ToBeVisibleAsync();

        // Click the Register link
        await Page.GetByText("Public Timeline Filter by:").ClickAsync();
        await Page.GetByRole(AriaRole.Link, new() { Name = "Register" }).ClickAsync();

        // Creating a new user
        await Page.GetByRole(AriaRole.Textbox, new() { Name = "Email" }).ClickAsync();
        await Page.GetByRole(AriaRole.Textbox, new() { Name = "Email" }).FillAsync("test");
        await Page.GetByRole(AriaRole.Textbox, new() { Name = "Email" }).PressAsync("Alt+@");
        await Page.GetByRole(AriaRole.Textbox, new() { Name = "Email" }).FillAsync("test@test.test");

        // Writing the password for the new user
        await Page.GetByRole(AriaRole.Textbox, new() { Name = "Password", Exact = true }).ClickAsync();
        await Page.GetByRole(AriaRole.Textbox, new() { Name = "Password", Exact = true }).FillAsync("test123");
        await Page.GetByRole(AriaRole.Textbox, new() { Name = "Confirm Password" }).ClickAsync();
        await Page.GetByRole(AriaRole.Textbox, new() { Name = "Confirm Password" }).FillAsync("test123");

        // Clicking the register button
        await Page.GetByRole(AriaRole.Button, new() { Name = "Register" }).ClickAsync();

        // Confirming account
        await Page.GetByRole(AriaRole.Link, new() { Name = "Click here to confirm your account" }).ClickAsync();

        // Logging in with the new user
        await Page.GetByRole(AriaRole.Link, new() { Name = "Login" }).ClickAsync();
        await Page.GetByRole(AriaRole.Textbox, new() { Name = "Email" }).ClickAsync();
        await Page.GetByRole(AriaRole.Textbox, new() { Name = "Email" }).FillAsync("test");
        await Page.GetByRole(AriaRole.Textbox, new() { Name = "Email" }).PressAsync("Alt+@");
        await Page.GetByRole(AriaRole.Textbox, new() { Name = "Email" }).FillAsync("test@test.test");
        await Page.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).ClickAsync();
        await Page.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).FillAsync("test123");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync();

        // Expect that the My Observations link is visible after login
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "My Observations" })).ToBeVisibleAsync();

        // Click the My Observations link
        await Page.GetByRole(AriaRole.Link, new() { Name = "My Observations" }).ClickAsync();


        // Expect that the observation box is visible 
        await Expect(Page.GetByRole(AriaRole.Textbox)).ToBeVisibleAsync();

        // Click on the observations box 
        await Page.GetByRole(AriaRole.Textbox).ClickAsync();

        // Write a observation
        await Page.GetByRole(AriaRole.Textbox).FillAsync("this is a test observation");

        // Click on the Post button
        await Page.GetByRole(AriaRole.Button, new() { Name = "Post" }).ClickAsync();

        // Click the Public Observations link
        await Page.GetByRole(AriaRole.Link, new() { Name = "Public Observations" }).ClickAsync();

        // Expect that the observation is visible with the correct author
        await Expect(Page.Locator("li").Filter(new() { HasText = "test this is a test observation" })).ToBeVisibleAsync();
        Console.WriteLine(Directory.GetCurrentDirectory());

        //File.Delete("../../../../../src/Bison.Web/mybison.db");
    }
}