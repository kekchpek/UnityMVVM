using System;
using CCG.Core;
using CCG.MVVM.MainScreen.ViewModel;
using CCG.MVVM.TimeCounter;
using CCG.Tests.Editor.Core;
using Kekchpek.DragonData;
using NSubstitute;
using NUnit.Framework;
using SurvivedWarrior.MVVM.Models.Time;

namespace CCG.Tests.Editor
{
    public class TimeCounterTests
    {
        [Test]
        public void TimeChanged_TimeCounted()
        {
            // Arrange
            var (timeManager, timeProp) = CreateTimeManager();
            var testApp = TestApplication.Create(rebindMap: new []
            {
                (typeof(ITimeManager), (object)timeManager)
            });
            
            // Act
            testApp.Start();
            testApp.ClickPlayButton();
            var counter = testApp
                .GetViewModel<IMainScreenViewModel>(ViewLayerIds.MainUI)
                .GetSubview<ITimeCounterViewModel>();
            timeProp.Value += TimeSpan.TicksPerSecond;

            // Assert
            Assert.AreEqual(1f, counter.TimeInSeconds.Value);
        }
        
        [Test]
        public void Initialization_TimeIsZero()
        {
            // Arrange
            var (timeManager, _) = CreateTimeManager();
            var testApp = TestApplication.Create(rebindMap: new []
            {
                (typeof(ITimeManager), (object)timeManager)
            });
            
            // Act
            testApp.Start();
            testApp.ClickPlayButton();
            var counter = testApp
                .GetViewModel<IMainScreenViewModel>(ViewLayerIds.MainUI)
                .GetSubview<ITimeCounterViewModel>();

            // Assert
            Assert.AreEqual(0f, counter.TimeInSeconds.Value);
        }
        
        [Test]
        public void TimeChanged_ButPopupOpened_TimeNotCounted()
        {
            // Arrange
            var (timeManager, timeProp) = CreateTimeManager();
            var testApp = TestApplication.Create(rebindMap: new []
            {
                (typeof(ITimeManager), (object)timeManager)
            });
            
            // Act
            testApp.Start();
            testApp.ClickPlayButton();
            var mainScreen = testApp
                .GetViewModel<IMainScreenViewModel>(ViewLayerIds.MainUI);
            var counter = mainScreen
                .GetSubview<ITimeCounterViewModel>();
            mainScreen.OnPopupButtonClicked();
            timeProp.Value += 1000;

            // Assert
            Assert.AreEqual(0f, counter.TimeInSeconds.Value);
        }

        private static (ITimeManager Manager, Mutable<long> Timestamp) CreateTimeManager()
        {
            var timeManager = Substitute.For<ITimeManager>();
            var timestamp = new DragonDataEnvironment().GetValue<long>("UnityMVVM." + nameof(ITimeManager.CurrentTimestamp));
            timeManager.CurrentTimestamp.Returns((Bindable<long>)timestamp);
            return (timeManager, timestamp);
        }
    }
}