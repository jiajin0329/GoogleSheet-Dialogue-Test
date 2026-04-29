// using System.Threading.Tasks;
// using NUnit.Framework;
// namespace ProjectFindMonsterGirl
// {
//     public class VisitingModelUnitTest
//     {
//         private VisitingModel _model;
//         private Datas _data;

//         [Test]
//         public void CheckGenerateGuest()
//         {
//             _data = new();
//             _model = new(_data);
//             _model.GenerateGuestId();

//             Assert.IsTrue(_data.outsideGuestQueue.Count > 0);
//         }

//         [Test]
//         public void CheckKnockDoor()
//         {
//             _data = new();
//             _model = new(_data);
//             bool _isKnockDoor = false;
//             _model.AddKnockDoorListener(() => _isKnockDoor = true);
//             _model.KnockDoor();

//             Assert.AreEqual(true, _isKnockDoor);
//         }

//         [Test]
//         public async Task ChkeckWaitRandomTimeKnockDoor()
//         {
//             _data = new();
//             _model = new(_data);
//             _model.GenerateGuestId();
//             bool _isKnockDoor = false;
//             _model.AddKnockDoorListener(() => _isKnockDoor = true);
//             await _model.WaitRandomTimeKnockDoor();

//             Assert.AreEqual(true, _isKnockDoor);
//         }

//         [Test]
//         public async Task CheckCantWaitRandomTimeKnockDoorWhenGuestQueueIsEmpty()
//         {
//             _data = new();
//             _model = new(_data);
//             bool _isKnockDoor = false;
//             _model.AddKnockDoorListener(() => _isKnockDoor = true);
//             await _model.WaitRandomTimeKnockDoor();

//             Assert.AreEqual(false, _isKnockDoor);
//         }

//         [Test]
//         public async Task CheckStart()
//         {
//             _data = new();
//             _model = new(_data);
//             bool _isKnockDoor = false;
//             _model.AddKnockDoorListener(() => _isKnockDoor = true);
//             await _model.Start();

//             Assert.IsTrue(_data.outsideGuestQueue.Count > 0);
//             Assert.AreEqual(true, _isKnockDoor);
//         }

//         [Test]
//         public async Task CheckAnswerDoorBeforeStart()
//         {
//             _data = new();
//             _model = new(_data);

//             bool _isAnswerDoor = false;
//             _model.AddAnswerDoorSuccessListener(() => _isAnswerDoor = true);
//             _model.AnswerDoor();

//             Assert.AreEqual(false, _isAnswerDoor);
//         }

//         [Test]
//         public async Task CheckCantAnswerDoorAfterStart()
//         {
//             _data = new();
//             _model = new(_data);
//             await _model.Start();

//             int _previousQueueCount = _data.outsideGuestQueue.Count;
//             bool _isAnswerDoor = false;
//             _model.AddAnswerDoorSuccessListener(() => _isAnswerDoor = true);
//             _model.AnswerDoor();

//             Assert.AreEqual(true, _isAnswerDoor);
//         }

//         [Test]
//         public async Task CheckNextKnockDoor()
//         {
//             _data = new();
//             _model = new(_data);
//             await _model.Start();
//             _model.AnswerDoor();
//             bool _isKnockDoor = false;
//             _model.AddKnockDoorListener(() => _isKnockDoor = true);
//             await _model.WaitRandomTimeKnockDoor();

//             Assert.AreEqual(true, _isKnockDoor);
//         }
        
//         [Test]
//         public async Task CheckCantAnswerDoorNoNextKnockDoorYet()
//         {
//             _data = new();
//             _model = new(_data);
//             await _model.Start();

//             _model.AnswerDoor();

//             int _previousQueueCount = _data.outsideGuestQueue.Count;
//             bool _isAnswerDoor = false;
//             _model.AddAnswerDoorSuccessListener(() => _isAnswerDoor = true);
//             _model.AnswerDoor();

//             Assert.AreEqual(false, _isAnswerDoor);
//         }
//     }
// }

