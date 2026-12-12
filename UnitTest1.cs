
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace FirstTests;

public class Tests
{
    private IWebDriver driver = null!;

    // Khởi tạo Chrome trước mỗi Test
    [SetUp]
    public void Setup()
    {
        driver = new ChromeDriver();
        driver.Manage().Window.Maximize();
    }

    // Test 1: Kiểm tra mở trang SauceDemo
    [Test]
    public void MoTrangChu_SauceDemo_ThanhCong()
    {
        driver.Navigate().GoToUrl("https://www.saucedemo.com/");

        // Kiểm tra tiêu đề trang
        Assert.That(driver.Title, Is.EqualTo("Swag Labs"));

        // Kiểm tra ô Username hiển thị
        IWebElement username = driver.FindElement(By.Id("user-name"));
        Assert.That(username.Displayed, Is.True);

        // Kiểm tra ô Password hiển thị
        IWebElement password = driver.FindElement(By.Id("password"));
        Assert.That(password.Displayed, Is.True);

        // Kiểm tra nút Login hiển thị
        IWebElement loginButton = driver.FindElement(By.Id("login-button"));
        Assert.That(loginButton.Displayed, Is.True);
    }

    // Đóng Chrome sau mỗi Test
    [TearDown]
    public void TearDown()
    {
        driver.Quit();
        driver.Dispose();
    }
}
