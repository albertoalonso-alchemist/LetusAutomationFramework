using Microsoft.Extensions.Logging;
using LetusAutomationFramework.Hooks;
using LetusAutomationFramework.Pages;
using LetusAutomationFramework.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LetusAutomationFramework.Tests
{
  
        public class TestTest2 : HooksBase
        {
            private readonly ILogger logger;
            private readonly DemoQaMainPage demoqaMainPage;


            public TestTest2(HooksFixture fixture) : base(fixture)
            {
                logger = (ILogger)LoggerFactoryBuilder.CreateLogger(this.GetType());
                demoqaMainPage = new DemoQaMainPage(Page);

            }


            [Fact]
            public async Task TestingTestTest3()
            {

                TestConextHelper.SetTestName();

                await RunSafe(async () => {
                    var title = await Page.TitleAsync();
                    logger.LogInformation("Este es el título de la página:{title} ", title);
                    await demoqaMainPage.elementsModule();
                    Assert.Equal("DEMOQA", await Page.TitleAsync());

                });

            }

            [Fact]
            public async Task TestingTestTest4()
            {
                TestConextHelper.SetTestName();
                logger.LogInformation("Iniciando {test} ", TestContextProvider.TestName);

                await RunSafe(async () => {
                    var title = await Page.TitleAsync();
                    logger.LogInformation("Este es el título de la página:{title} ", title);
                    await demoqaMainPage.elementsModule();
                    Assert.Equal("DEMOQAQ", await Page.TitleAsync());
                    logger.LogInformation("Finalizando {test} ", TestContextProvider.TestName);
                });
            }
        }
    }

