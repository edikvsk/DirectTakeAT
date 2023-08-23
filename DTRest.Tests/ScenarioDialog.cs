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

            // Act                      
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mp4H265Aac); //mp4_h265_aac
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destinationMp4H265Aac); //destination_mp4_h265_aac
            string resultRemovingPreset = await RestApiMethods.RemovePreset(0);
            string resultMessageState = await RestApiMethods.GetMessageState();
            string[] messageStates = 
            { 
                "IsDialog",
                "DialogContent", 
                "DialogButtons" 
            };
            bool isEqual = true;
            try
            {
                foreach (string state in messageStates)
                {
                    if (!resultMessageState.Contains(state))
                    {
                        isEqual = false;
                        break;
                    }
                }

                output.WriteLine($"Required states in response:\n{string.Join(",\n", messageStates)}");
                output.WriteLine($"\nResponse:\n{string.Join(",\n", resultMessageState)}");
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
            }

            // Assert
            Assert.True(isEqual);

        }
    }
}

