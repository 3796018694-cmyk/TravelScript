using TravelScript.UnitTest.CoreTests.RecognitionTests.OCRTests;
using TravelScript.UnitTest.GameTaskTests.AutoFishingTests;
using TravelScript.UnitTest.GameTaskTests.GetGridIconsTests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelScript.UnitTest
{
    [CollectionDefinition("Init Collection")]
    public class InitCollection : ICollectionFixture<PaddleFixture>, ICollectionFixture<TorchFixture>, ICollectionFixture<LocalizationFixture>, ICollectionFixture<GridIconModelFixture>
    {
    }
}
