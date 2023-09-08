﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit.Abstractions;
using XUnit.Project.Attributes;

namespace DTRest.Tests
{
    public class ScenarioDialog
    {
        private readonly ITestOutputHelper output;

        public ScenarioDialog(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(53)]
        public async void GetMessageState()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            async void CallPopUp()
            {
                string resultRemovingPreset = await RestApiMethods.RemovePreset(0);
            }

            // Act                      
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mp4H265Aac);
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destinationMp4H265Aac); 
            string resultRemovingPreset = "";
            
            Thread thread = new Thread(CallPopUp);
            thread.Start();

            Thread.Sleep(1000);

            string resultMessageState = await RestApiMethods.GetMessageState();
            Thread.Sleep(1000);
            string resultClickOk = await RestApiMethods.TakeAction();
            Thread.Sleep(2000);
            
            output.WriteLine("\nResult of preset adding: " + resultPresetAdding);
            output.WriteLine("\nResult of destination adding: " + resultAddingDest);
            output.WriteLine("\nMessageState result: " + resultMessageState);
            output.WriteLine("\nResult of clicking Ok on dialog button: " + resultClickOk);

            await Utils.ClearAllEntities();
            
            // Assert
            Assert.Equal("OK", resultClickOk);

        }
    }
}

