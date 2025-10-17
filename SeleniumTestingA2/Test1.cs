using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;
using static System.Net.WebRequestMethods;

namespace SeleniumTestingA2 {
    [TestClass]
    public class SeleniumTests {
        private IWebDriver driver; // Define what will be the web driver

        private void FillRegistrationForm(string province, string participantCount, string days) {
            driver.FindElement(By.Id("firstName")).SendKeys("Evan");                        // Enter my name
            driver.FindElement(By.Id("lastName")).SendKeys("Travis");                      // Last name
            driver.FindElement(By.Id("address")).SendKeys("3828 Piermont Dr");            // Walter whites address

            driver.FindElement(By.Id("city")).SendKeys("Branchton");                    // A city
            driver.FindElement(By.Id("postalCode")).SendKeys("A1A 1A1");               // A postal code

            driver.FindElement(By.Id("phone")).SendKeys("123-456-7890");             // A phone number

            var provinceDropDown = new SelectElement(driver.FindElement(By.Id("province")));
            provinceDropDown.SelectByValue(province);                               // A passed province

            driver.FindElement(By.Id("email")).SendKeys("Etravis9851@gmail.com"); // My email

            driver.FindElement(By.Id("numberOfParticipants")).SendKeys(participantCount); // A passed participant

            var daysDropDown = new SelectElement(driver.FindElement(By.Id("daysRegistered"))); 
            daysDropDown.SelectByValue(days);                                // How many days (by value this time) 
        }

        [TestInitialize]
        public void Setup() {                    // Setup the chrome pages before each test
            driver = new ChromeDriver();        // Open chrome
            driver.Manage().Window.Maximize(); // Maximize the window
        }

        ///////////// PROVINCE SELECTION /////////////
        [TestMethod]
        public void Fill_Form_Ontario_Verify_viewRegistration_Opened() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html"); // Open the locally hosted website

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));        // find the register button on the web page

            string province = "ON";
            string participants = "1";
            string days = "day1";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            // Assert
            Assert.IsTrue(driver.Url.Contains("viewRegistration"), "The registration page did not open correctly.");
        }

        [TestMethod]
        public void Fill_Form_Alberta_Verify_viewRegistration_Opened() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "AB";
            string participants = "1";
            string days = "day1";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            // Assert
            Assert.IsTrue(driver.Url.Contains("viewRegistration"), "The registration page did not open correctly.");
        }

        [TestMethod]
        public void Fill_Form_BritishColombia_Verify_viewRegistration_Opened() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "BC";
            string participants = "1";
            string days = "day1";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            // Assert
            Assert.IsTrue(driver.Url.Contains("viewRegistration"), "The registration page did not open correctly.");
        }

        [TestMethod]
        public void Fill_Form_Manitoba_Verify_viewRegistration_Opened() { // NOTE: Manitoba will fail --> Bug #1

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "MB";
            string participants = "1";
            string days = "day1";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(d => d.Url.Contains("viewRegistration"));

            // Assert
            Assert.IsTrue(driver.Url.Contains("viewRegistration"), "The registration page did not open correctly.");
        }

        [TestMethod]
        public void Fill_Form_NewBrunswick_Verify_viewRegistration_Opened() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "NB";
            string participants = "1";
            string days = "day1";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            // Assert
            Assert.IsTrue(driver.Url.Contains("viewRegistration"), "The registration page did not open correctly.");
        }

        [TestMethod]
        public void Fill_Form_NewFoundlandandLabrador_Verify_viewRegistration_Opened() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "NL";
            string participants = "1";
            string days = "day1";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            // Assert
            Assert.IsTrue(driver.Url.Contains("viewRegistration"), "The registration page did not open correctly.");
        }

        [TestMethod]
        public void Fill_Form_NovaScotia_Verify_viewRegistration_Opened() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "NS";
            string participants = "1";
            string days = "day1";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            // Assert
            Assert.IsTrue(driver.Url.Contains("viewRegistration"), "The registration page did not open correctly.");
        }

        [TestMethod]
        public void Fill_Form_PEI_Verify_viewRegistration_Opened() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "PE";
            string participants = "1";
            string days = "day1";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            // Assert
            Assert.IsTrue(driver.Url.Contains("viewRegistration"), "The registration page did not open correctly.");
        }

        [TestMethod]
        public void Fill_Form_Quebec_Verify_viewRegistration_Opened() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "QC";
            string participants = "1";
            string days = "day1";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            // Assert
            Assert.IsTrue(driver.Url.Contains("viewRegistration"), "The registration page did not open correctly.");
        }

        [TestMethod]
        public void Fill_Form_Seskatchewan_Verify_viewRegistration_Opened() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "SK";
            string participants = "1";
            string days = "day1";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            // Assert
            Assert.IsTrue(driver.Url.Contains("viewRegistration"), "The registration page did not open correctly.");
        }

        [TestMethod]
        public void Fill_Form_NWTerritories_Verify_viewRegistration_Opened() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "NT";
            string participants = "1";
            string days = "day1";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            // Assert
            Assert.IsTrue(driver.Url.Contains("viewRegistration"), "The registration page did not open correctly.");
        }

        [TestMethod]
        public void Fill_Form_Nunavut_Verify_viewRegistration_Opened() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "NU";
            string participants = "1";
            string days = "day1";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            // Assert
            Assert.IsTrue(driver.Url.Contains("viewRegistration"), "The registration page did not open correctly.");
        }

        [TestMethod]
        public void Fill_Form_Yukon_Verify_viewRegistration_Opened() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "YT";
            string participants = "1";
            string days = "day1";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            // Assert
            Assert.IsTrue(driver.Url.Contains("viewRegistration"), "The registration page did not open correctly.");
        }


        ///////////// PARTICIPATE COUNT /////////////
        [TestMethod]
        public void Fill_Form_1_Participant_Verify_viewRegistration_Opened() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "ON";
            string participants = "1";
            string days = "day1";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            // Assert
            Assert.IsTrue(driver.Url.Contains("viewRegistration"), "The registration page did not open correctly.");
        }

        [TestMethod]
        public void Fill_Form_2_Participant_Verify_viewRegistration_Opened() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "ON";
            string participants = "2";
            string days = "day1";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            // Assert
            Assert.IsTrue(driver.Url.Contains("viewRegistration"), "The registration page did not open correctly.");
        }

        [TestMethod]
        public void Fill_Form_3_Participant_Verify_viewRegistration_Opened() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "ON";
            string participants = "3";
            string days = "day1";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            // Assert
            Assert.IsTrue(driver.Url.Contains("viewRegistration"), "The registration page did not open correctly.");
        }

        [TestMethod]
        public void Fill_Form_4_Participant_Verify_viewRegistration_Opened() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "ON";
            string participants = "4";
            string days = "day1";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            // Assert
            Assert.IsTrue(driver.Url.Contains("viewRegistration"), "The registration page did not open correctly.");
        }

        [TestMethod]
        public void Fill_Form_5_Participant_Verify_viewRegistration_Opened() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "ON";
            string participants = "5";
            string days = "day1";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            // Assert
            Assert.IsTrue(driver.Url.Contains("viewRegistration"), "The registration page did not open correctly.");
        }

        [TestMethod]
        public void Fill_Form_6_Participant_Verify_viewRegistration_Opened() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "ON";
            string participants = "6";
            string days = "day1";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            // Assert
            Assert.IsTrue(driver.Url.Contains("viewRegistration"), "The registration page did not open correctly.");
        }


        ///////////// REGISTRANT DAY 1 CHARGE /////////////
        [TestMethod]
        public void Fill_Form_1_Participant_1_Day_Registration_Is_450() { 

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "ON";
            string participants = "1";
            string days = "day1";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            IWebElement price = driver.FindElement(By.Id("price")); // Find the price text
            string priceValue = price.GetAttribute("value");       // Convert the IWebElement into a string

            // Assert
            Assert.AreEqual("$450", priceValue, "Expected total cost to be 450 for 1 participant on day 1.");
        }

        [TestMethod]
        public void Fill_Form_3_Participant_1_Day_Registration_Is_1350() { 

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "ON";
            string participants = "3";
            string days = "day1";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            IWebElement price = driver.FindElement(By.Id("price")); // Find the price text
            string priceValue = price.GetAttribute("value");       // Convert the IWebElement into a string

            // Assert
            Assert.AreEqual("$1350", priceValue, "Expected total cost to be $1350 for 3 participant(s) on day 1.");
        }

        [TestMethod]
        public void Fill_Form_3_Participant_BothDays_Then_1_Day_Registration_Is_1350() { // NOTE: 1 person day 1 test fails --> Bug #2 

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "ON";
            string participants = "1";
            string dayEntered1 = "both";   // day1, day2, Both days
            string dayEntered2 = "day1";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, dayEntered1); // Enter the accidental click of bothdays

            var daysDropDown = new SelectElement(driver.FindElement(By.Id("daysRegistered"))); // Update the dropdown menu
            daysDropDown.SelectByValue(dayEntered2);                              

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            IWebElement price = driver.FindElement(By.Id("price")); // Find the price text
            string priceValue = price.GetAttribute("value");       // Convert the IWebElement into a string

            // Assert
            Assert.AreEqual("$1350", priceValue, "Expected total cost to be 450 for 3 participant(s) on day 1.");
        }

        ///////////// REGISTRANT DAY 2 CHARGE /////////////
        [TestMethod]
        public void Fill_Form_1_Participant_2_Day_Registration_Is_450() { 

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "ON";
            string participants = "1";
            string days = "day2";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            IWebElement price = driver.FindElement(By.Id("price")); // Find the price text
            string priceValue = price.GetAttribute("value");       // Convert the IWebElement into a string

            // Assert
            Assert.AreEqual("$350", priceValue, "Expected total cost to be 350 for 1 participant on day 2.");
        }

        [TestMethod]
        public void Fill_Form_3_Participant_2_Day_Registration_Is_1350() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "ON";
            string participants = "3";
            string days = "day2";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            IWebElement price = driver.FindElement(By.Id("price")); // Find the price text
            string priceValue = price.GetAttribute("value");       // Convert the IWebElement into a string

            // Assert
            Assert.AreEqual("$1050", priceValue, "Expected total cost to be $1050 for 3 participant(s) on day 2.");
        }

        [TestMethod]
        public void Fill_Form_3_Participant_BothDays_Then_2_Day_Registration_Is_1350() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "ON";
            string participants = "1";
            string dayEntered1 = "both";   // day1, day2, Both days
            string dayEntered2 = "day2";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, dayEntered1); // Enter the accidental click of bothdays

            var daysDropDown = new SelectElement(driver.FindElement(By.Id("daysRegistered"))); // Update the dropdown menu
            daysDropDown.SelectByValue(dayEntered2);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            IWebElement price = driver.FindElement(By.Id("price")); // Find the price text
            string priceValue = price.GetAttribute("value");       // Convert the IWebElement into a string

            // Assert
            Assert.AreEqual("$1050", priceValue, "Expected total cost to be $1050 for 3 participant(s) on day 2.");
        }

        ///////////// REGISTRANT BOTH DAY CHARGE /////////////
        [TestMethod]
        public void Fill_Form_1_Participant_Both_Days_Registration_Is_750() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "ON";
            string participants = "1";
            string days = "both";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            IWebElement price = driver.FindElement(By.Id("price")); // Find the price text
            string priceValue = price.GetAttribute("value");       // Convert the IWebElement into a string

            // Assert
            Assert.AreEqual("$750", priceValue, "Expected total cost to be 750 for 1 participant for both days.");
        }

        [TestMethod]
        public void Fill_Form_3_Participant_Both_Days_Registration_Is_2250() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "ON";
            string participants = "3";
            string days = "both";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            IWebElement price = driver.FindElement(By.Id("price")); // Find the price text
            string priceValue = price.GetAttribute("value");       // Convert the IWebElement into a string

            // Assert
            Assert.AreEqual("$2250", priceValue, "Expected total cost to be $2250 for 3 participant(s) for both days.");
        }

        [TestMethod]
        public void Fill_Form_3_Participant_2_Day_Then_Both_Days_Registration_Is_2250() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "ON";
            string participants = "3";
            string dayEntered1 = "day2";   // day1, day2, Both days
            string dayEntered2 = "both";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, dayEntered1); // Enter the accidental click of bothdays

            var daysDropDown = new SelectElement(driver.FindElement(By.Id("daysRegistered"))); // Update the dropdown menu
            daysDropDown.SelectByValue(dayEntered2);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            IWebElement price = driver.FindElement(By.Id("price")); // Find the price text
            string priceValue = price.GetAttribute("value");       // Convert the IWebElement into a string

            // Assert
            Assert.AreEqual("$2250", priceValue, "Expected total cost to be $2250 for 3 participant(s) for both days.");
        }

        ///////////// REGISTRANT MORE THAN 5 CHARGE /////////////
        [TestMethod]
        public void Fill_Form_6_Participant_1_Day_Registration_Is_2430() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "ON";
            string participants = "6";
            string days = "day1";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            IWebElement price = driver.FindElement(By.Id("price")); // Find the price text
            string priceValue = price.GetAttribute("value");       // Convert the IWebElement into a string

            // Assert
            Assert.AreEqual("$2430", priceValue, "Expected total cost to be 2430 for 6 participant(s) on day 1.");
        }

        [TestMethod]
        public void Fill_Form_6_Participant_2_Day_Registration_Is_1890() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "ON";
            string participants = "6";
            string days = "day2";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            IWebElement price = driver.FindElement(By.Id("price")); // Find the price text
            string priceValue = price.GetAttribute("value");       // Convert the IWebElement into a string

            // Assert
            Assert.AreEqual("$1890", priceValue, "Expected total cost to be 1890 for 6 participant(s) on day 2.");
        }

        [TestMethod]
        public void Fill_Form_6_Participant_Both_Days_Registration_Is_4050() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "ON";
            string participants = "6";
            string days = "both";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            IWebElement price = driver.FindElement(By.Id("price")); // Find the price text
            string priceValue = price.GetAttribute("value");       // Convert the IWebElement into a string

            // Assert
            Assert.AreEqual("$4050", priceValue, "Expected total cost to be 4050 for 6 participant(s) for both days.");
        }


        ///////////// LINK VALIDITY /////////////
        [TestMethod]
        public void Click_Link_To_Conestoga_College_Get_Home_Page() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            IWebElement conestogaLink = driver.FindElement(By.LinkText("Link to Conestoga College")); // Find the conestoga link on the page

            // Act
            conestogaLink.Click(); // Simulate a click of the conestoga 

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("https://www.conestogac.on.ca/about"));  // Stop when the link is on the conestoga page at all

            // Assert
            Assert.IsTrue(driver.Url == "https://www.conestogac.on.ca/about", "The Conestoga link did not open correct page."); // Check if we are on the conest homepage given the url
        }

        [TestMethod]
        public void Click_Home_link_Get_Home_Page() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            IWebElement homeLink = driver.FindElement(By.LinkText("Home")); // Find the home link on the page

            // Act
            homeLink.Click(); // Simulate a click of the home link 

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("http://localhost/register/index.html"));  // Stop when the link is on the home page

            // Assert
            Assert.IsTrue(driver.Url == "http://localhost/register/index.html", "The home link did not open correct page."); // Check if we are on the registration homepage given the url
        }

        [TestMethod]
        public void Fill_Form_Register_Then_Click_Home_link_Get_Home_Page() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "ON";
            string participants = "6";
            string days = "both";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days);

            registerBtn.Click(); // Simulate a click of the registration

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(link => link.Url.Contains("viewRegistration"));

            IWebElement homeLink = driver.FindElement(By.LinkText("Home")); // Find the home link on the registration page
            homeLink.Click(); // Simulate a click of the home link

            wait.Until(link => link.Url.Contains("http://localhost/register/index.html"));


            // Assert
            Assert.IsTrue(driver.Url == "http://localhost/register/index.html", "The home link did not open correct page."); // Check if we are on the registration homepage given the url
        }

        [TestMethod]
        public void Enter_Name_Click_THE_EVENT_link_Get_Cleared_Home_Page() {

            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");

            IWebElement eventLink = driver.FindElement(By.LinkText("THE Event!")); // Find the event link on the registration page
            IWebElement firstNameField = driver.FindElement(By.Id("firstName"));  // Find the firstName web element

            // Act
            firstNameField.SendKeys("Evan");  // Enter my name
            eventLink.Click();               // Simulate a click of the event link

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(d => d.Url == "http://localhost/register/index.html");

            IWebElement firstNameFieldNew = driver.FindElement(By.Id("firstName"));  // Find the new firstName web element

            // Assert
            string firstNameValue = firstNameFieldNew.GetAttribute("value"); // Read the current value of first name
            Assert.AreEqual("", firstNameValue, "The firstName field was not cleared after clicking the event link."); // Verify first name is now empty
        }

        [TestMethod]
        public void Fill_Form_Register_Then_Click_Event_link_Get_Cleared_Home_Page() {
            // Arrange
            driver.Navigate().GoToUrl("http://localhost/register/index.html");
            
            var registerBtn = driver.FindElement(By.Id("btnSubmit"));

            string province = "ON";
            string participants = "1";
            string days = "day1";   // day1, day2, Both days

            // Act
            FillRegistrationForm(province, participants, days); // Fill out form
            registerBtn.Click();                               // Simulate a click of the register button

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(d => d.Url == "http://localhost/register/viewRegistration.html"); // Verify we are on the viewRegistration page

            IWebElement eventLink = driver.FindElement(By.LinkText("THE Event!")); // Find the event link on the new view registration page

            eventLink.Click(); // Simulate a click of the event button

            IWebElement firstNameFieldNew = driver.FindElement(By.Id("firstName"));  // Find the new firstName web element

            // Assert
            string firstNameValue = firstNameFieldNew.GetAttribute("value"); // Read the current value of first name
            Assert.AreEqual("", firstNameValue, "The firstName field was not cleared after clicking the event link."); // Verify first name is now empty (and therefore all fields)
        }

        [TestCleanup]
        public void Cleanup() {
            driver.Quit(); // close the browser
        }
    }
}

