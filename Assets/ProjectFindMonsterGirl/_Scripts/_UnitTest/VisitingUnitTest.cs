// using System.Threading.Tasks;
// using NUnit.Framework;
// namespace ProjectFindMonsterGirl
// {
//     public class VisitingUnitTest
//     {
//         private VisitingModel _model;
//         private VisitingView _view;
//         private Datas _data;

//         [Test]
//         public void CheckInitialize()
//         {
//             _data = new();
//             _model = new(_data);
//             VisitingView.Variable _variable = VisitingView.BuildTestVariable();
//             _view = new(_variable);
//             Visiting _visiting = new(_model, _view);
//             _visiting.Initialize();

//             Assert.AreEqual(0, _data.outsideGuestQueue.Count);
//             Assert.AreEqual(false, _data.isKnockDoor);
//             Assert.AreEqual(false, _variable.ui.activeSelf);
//             Assert.AreEqual(false, _variable.knockDoorSprite.activeSelf);
//         }

//         [Test]
//         public async Task CheckStart()
//         {
//             _data = new();
//             _model = new(_data);
//             VisitingView.Variable _variable = VisitingView.BuildTestVariable();
//             _view = new(_variable);
//             Visiting _visiting = new(_model, _view);
//             _visiting.Initialize();
//             await _visiting.Start();

//             Assert.IsTrue(_data.outsideGuestQueue.Count > 0);
//             Assert.AreEqual(true, _data.isKnockDoor);
//             Assert.AreEqual(false, _variable.ui.activeSelf);
//             Assert.AreEqual(true, _variable.knockDoorSprite.activeSelf);
//         }
//     }
// }

