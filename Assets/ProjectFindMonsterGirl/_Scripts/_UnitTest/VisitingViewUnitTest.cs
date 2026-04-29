// using NUnit.Framework;
// namespace ProjectFindMonsterGirl
// {
//     public class VisitingViewUnitTest
//     {
//         private VisitingView _view;

//         [Test]
//         public void CheckInitialize()
//         {
//             VisitingView.Variable _variable = VisitingView.BuildTestVariable();
//             _view = new(_variable);
//             _view.Initialize();

//             Assert.AreEqual(false, _variable.ui.activeSelf);
//             Assert.AreEqual(false, _variable.knockDoorSprite.activeSelf);
//         }

//         [Test]
//         public void CheckOpenUI()
//         {
//             VisitingView.Variable _variable = VisitingView.BuildTestVariable();
//             _view = new(_variable);
//             _view.OpenUI();

//             Assert.AreEqual(true, _variable.ui.activeSelf);
//         }

//         [Test]
//         public void CheckCloseUI()
//         {
//             VisitingView.Variable _variable = VisitingView.BuildTestVariable();
//             _view = new(_variable);
//             _view.CloseUI();

//             Assert.AreEqual(false, _variable.ui.activeSelf);
//         }

//         [Test]
//         public void CheckShowKnockDoorSprite()
//         {
//             VisitingView.Variable _variable = VisitingView.BuildTestVariable();
//             _view = new(_variable);
//             _view.Initialize();
//             _view.ShowKnockDoorSprite();

//             Assert.AreEqual(true, _variable.knockDoorSprite.activeSelf);
//         }

//         [Test]
//         public void CheckHideKnockDoorSprite()
//         {
//             VisitingView.Variable _variable = VisitingView.BuildTestVariable();
//             _view = new(_variable);
//             _view.Initialize();
//             _view.HideKnockDoorSprite();

//             Assert.AreEqual(false, _variable.knockDoorSprite.activeSelf);
//         }
//     }
// }

