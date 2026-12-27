//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Packets.ClientPackets.Chat;
using NosCore.Packets.ClientPackets.Families;
using NosCore.Packets.ClientPackets.Inventory;
using NosCore.Packets.ClientPackets.Mates;
using NosCore.Packets.ClientPackets.Relations;
using NosCore.Packets.Enumerations;
using NosCore.Packets.Interfaces;
using NosCore.Packets.ServerPackets.Auction;
using NosCore.Packets.ServerPackets.Battle;
using NosCore.Packets.ServerPackets.CharacterSelectionScreen;
using NosCore.Packets.ServerPackets.Chats;
using NosCore.Packets.ServerPackets.Event;
using NosCore.Packets.ServerPackets.Exchanges;
using NosCore.Packets.ServerPackets.Inventory;
using NosCore.Packets.ServerPackets.Login;
using NosCore.Packets.ServerPackets.Map;
using NosCore.Packets.ServerPackets.Mates;
using NosCore.Packets.ServerPackets.Miniland;
using NosCore.Packets.ServerPackets.MiniMap;
using NosCore.Packets.ServerPackets.Groups;
using NosCore.Packets.ServerPackets.Player;
using NosCore.Packets.ServerPackets.Production;
using NosCore.Packets.ServerPackets.Quest;
using NosCore.Packets.ServerPackets.Quicklist;
using NosCore.Packets.ServerPackets.Relations;
using NosCore.Packets.ServerPackets.Shop;
using NosCore.Packets.ServerPackets.Specialists;
using NosCore.Packets.ServerPackets.UI;
using NosCore.Packets.ServerPackets.Visibility;
using NosCore.Packets.ServerPackets.Warehouse;
using NosCore.Shared.Enumerations;
using System.Collections.Generic;
using System.Linq;
using ServerGidxPacket = NosCore.Packets.ServerPackets.Families.GidxPacket;
using FcPacket = NosCore.Packets.ServerPackets.Families.FcPacket;
using FcSubPacket = NosCore.Packets.ServerPackets.Families.FcSubPacket;
using RaidopenPacket = NosCore.Packets.ClientPackets.Event.RaidopenPacket;

namespace NosCore.Packets.Tests
{
    [TestClass]
    public class SerializationTests
    {
        static readonly ISerializer Serializer = new Serializer(
            new[]
            {
                typeof(ClistPacket),
                typeof(EInfoNosMateHolderPacket),
                typeof(ServerExcListPacket),
                typeof(MlistPacket),
                typeof(MlistMaterialsPacket),
                typeof(MlistExchangePacket),
                typeof(MlistExchangeCostPacket),
                typeof(MlistMaterialSubPacket),
                typeof(QstlistPacket),
                typeof(QstiPacket),
                typeof(SayItemPacket),
                typeof(MloInfoPacket),
                typeof(NInvPacket),
                typeof(InvPacket),
                typeof(IvnPacket),
                typeof(QSlotPacket),
                typeof(RcbListPacket),
                typeof(DelayPacket),
                typeof(PdelayPacket),
                typeof(PslPacket),
                typeof(RpPacket),
                typeof(UseItemPacket),
                typeof(DlgPacket),
                typeof(WhisperPacket),
                typeof(InPacket),
                typeof(BlinitPacket),
                typeof(NsTestPacket),
                typeof(FinsPacket),
                typeof(GidxPacket),
                typeof(CInfoPacket),
                typeof(FStashAllPacket),
                typeof(WarehouseSubPacket),
                typeof(RbrPacket),
                typeof(RepayPacket),
                typeof(MlobjlstPacket),
                typeof(MltobjPacket),
                typeof(SuccessPacket),
                typeof(TargetOffPacket),
                typeof(ScriptPacket),
                typeof(GuriPacket),
                typeof(BiPacket),
                typeof(MsgiPacket),
                typeof(SayiPacket),
                typeof(BsPacket),
                typeof(FcPacket),
                typeof(CtNPacket),
                typeof(AtPacket),
                typeof(LevPacket),
                typeof(EventbPacket),
                typeof(ScPStcPacket),
                typeof(BfePacket),
                typeof(MallPacket),
                typeof(FtptPacket),
                typeof(ScpIndicatorPacket),
                typeof(ScnPacket),
                typeof(EsfPacket),
                typeof(SopenPacket),
                typeof(StbmPacket),
                typeof(MinipetPacket),
                typeof(PetskiPacket),
                typeof(PetsrPacket),
                typeof(DpskiPacket),
                typeof(RaidopenPacket),
                typeof(CInfoResetPacket),
                typeof(EffTPacket),
                typeof(EffObPacket),
                typeof(RankCoolPacket),
                typeof(PetCool2Packet),
                typeof(CtlPacket),
                typeof(StpmPacket),
                typeof(ClinitPacket),
                typeof(FlinitPacket),
                typeof(KdlinitPacket),
                typeof(SkyinitPacket),
                typeof(StpPacket),
                typeof(Stp2Packet),
                typeof(TbfPacket),
                typeof(QrPacket),
                typeof(SqstPacket),
                typeof(EInfoNpcMonsterPacket),
                typeof(InboxPacket),
                typeof(CreateFamilyPacket),
                typeof(EInfoWeaponPacket),
                typeof(EInfoShellPacket),
                typeof(QnamliPacket),
                typeof(NosCore.Packets.ClientPackets.UI.GuriPacket)
            });

        // The monster name ends the line, and a last field keeps its spaces unless it asks not
        // to. 929 of the 1109 monster-info lines in a capture carry a name with a space in it.
        [TestMethod]
        public void SerializeFcMatchesAPacketTrace()
        {
            var packet = Serializer.Serialize(new FcPacket
            {
                Faction = FactionType.Angel,
                MinutesUntilReset = 9300,
                Angel = new FcSubPacket { Mode = Act4WarMode.RaidOpen, SecondsLeft = 2132, TotalSeconds = 3600, IsMorcos = true },
                Demon = new FcSubPacket { Percentage = 57 }
            });

            Assert.AreEqual("fc 1 9300 0 3 2132 3600 0 1 0 0 0 57 0 0 0 0 0 0 0 0", packet);
        }

        [TestMethod]
        public void AnEscapedFieldIsReadBackWithItsSpaces()
        {
            var line = Serializer.Serialize(new EInfoNpcMonsterPacket { Name = "Fire Cannoneer" });

            var packet = (EInfoNpcMonsterPacket)new Deserializer(new[] { typeof(EInfoNpcMonsterPacket) }).Deserialize(line);

            Assert.AreEqual("Fire Cannoneer", packet.Name);
        }

        [TestMethod]
        public void SerializeEInfoNpcMonsterPacketEscapesTheName()
        {
            var testPacket = new EInfoNpcMonsterPacket
            {
                Name = "Fire Cannoneer"
            };

            var packet = Serializer.Serialize(testPacket);
            Assert.AreEqual("e_info 10 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 -1 Fire^Cannoneer", packet);
        }

        [TestMethod]
        public void SerializeBsPlaysAGroundSkillAtItsCell()
        {
            var packet = Serializer.Serialize(new BsPacket
            {
                VisualType = VisualType.Player,
                VisualId = 5,
                MapX = 30,
                MapY = 40,
                SkillVnum = 220,
                SkillCooldown = 30,
                AttackAnimation = 11,
                SkillEffect = 4321
            });

            Assert.AreEqual("bs 1 5 30 40 220 30 11 4321 0 0 1 1 0 0 0", packet);
        }

        [TestMethod]
        public void SerializeCtNStartsACellCast()
        {
            var packet = Serializer.Serialize(new CtNPacket
            {
                VisualType = VisualType.Player,
                VisualId = 190794,
                TargetVisualType = VisualType.Player,
                CastAnimationId = 25,
                SkillId = 1123
            });

            Assert.AreEqual("ct_n 1 190794 1 -1 25 -1 1123", packet);
        }

        [TestMethod]
        public void SerializeInboxAsksForAFamilyName()
        {
            var packet = Serializer.Serialize(new InboxPacket(new CreateFamilyPacket { FamilyName = string.Empty })
            {
                MaxLength = 14,
                Type = 1,
                Message = Game18NConstString.EnterFamilyName
            });

            Assert.AreEqual("inbox #glmk^ 14 1 191", packet);
        }

        [TestMethod]
        public void SerializeEInfoWeaponPacketWithTheShellLevelThenItsOptions()
        {
            var packet = Serializer.Serialize(new EInfoWeaponPacket
            {
                ItemVNum = 299,
                ShellRarity = 5,
                BoundCharacterId = 1,
                ShellOptionCount = 2,
                ShellLevel = 84,
                ShellOptions = new List<EInfoShellOptionSubPacket>
                {
                    new() { Level = 1, Type = 1, Value = 50 },
                    new() { Level = 2, Type = 15, Value = 12 }
                }
            });
            Assert.AreEqual("e_info 0 299 0 0 0 0 0 0 0 0 0 0 0 0 -1 5 1 2 84 1.1.50.0 2.15.12.0 0", packet);
        }

        [TestMethod]
        public void ThePityGaugeComesAfterTheShellLevel()
        {
            var packet = Serializer.Serialize(new EInfoWeaponPacket { ItemVNum = 299, PityGauge = 350 });
            Assert.AreEqual("e_info 0 299 0 0 0 0 0 0 0 0 0 0 0 0 -1 0 0 0 0 350", packet);
        }

        [TestMethod]
        public void AnEmptyOptionalListLeavesNoGap()
        {
            var packet = Serializer.Serialize(new EInfoWeaponPacket { ItemVNum = 299, ShellOptions = new List<EInfoShellOptionSubPacket>() });
            Assert.AreEqual("e_info 0 299 0 0 0 0 0 0 0 0 0 0 0 0 -1 0 0 0 0 0", packet);
        }

        [TestMethod]
        public void SerializeEInfoShellPacket()
        {
            var packet = Serializer.Serialize(new EInfoShellPacket
            {
                ItemVNum = 565,
                Level = 60,
                Rare = 5,
                Price = 200,
                ShellOptionCount = 1,
                ShellOptions = new List<EInfoShellOptionSubPacket> { new() { Level = 1, Type = 1, Value = 50 } }
            });
            Assert.AreEqual("e_info 9 565 60 5 200 1 1.1.50.0", packet);
        }

        [TestMethod]
        public void AllPacketsAreSerializable()
        {
            var serializer = new Serializer(typeof(IPacket).Assembly.GetTypes()
                .Where(p => p.GetInterfaces().Contains(typeof(IPacket)) && p.IsClass && !p.IsAbstract).ToList());
            Assert.IsNotNull(serializer);
        }

        [TestMethod]
        public void SerializePacketWithNullableOptional()
        {
            var testPacket = new NInvPacket
            {
                Items = new List<NInvItemSubPacket?>
                {
                    new NInvItemSubPacket
                    {
                        Type = 0,
                        Slot = 0,
                        Price = 0,
                        RareAmount = null,
                        UpgradeDesign = null,
                        VNum = 0
                    }
                }
            };

            var packet = Serializer.Serialize(testPacket);
            Assert.AreEqual("n_inv 0 0 0 0.0.0.-1.0", packet);
        }

        [TestMethod]
        public void SerializePacketWithNullableOptionalInside()
        {
            var testPacket = new GuriPacket
            {
                Type = GuriPacketType.Dance,
                Argument = 1,
                EntityId = 2,
                SecondArgument = null,
                Value = null,
            };

            var packet = Serializer.Serialize(testPacket);
            Assert.AreEqual("guri 2 1 2", packet);

            testPacket = new GuriPacket
            {
                Type = GuriPacketType.CharacterAnimation,
                Argument = 1,
                EntityId = 2,
                Value = 0,
                SecondValue = 0
            };

            packet = Serializer.Serialize(testPacket);
            Assert.AreEqual("guri 6 1 2 0 0", packet);

            testPacket = new GuriPacket
            {
                Type = GuriPacketType.TextInput,
                Argument = 1,
                EntityId = 2,
                SecondArgument = 0,
            };

            packet = Serializer.Serialize(testPacket);
            Assert.AreEqual("guri 10 1 0 2", packet);
        }


        [TestMethod]
        public void SerializePacketWithNonPacketListNonSplitted()
        {
            var testPacket = new ClistPacket
            {
                Name = "test",
                Equipments = new List<short?>() { null, null, null, null, null, null, null, null, null, null },
                Pets = new List<short?>() { null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null },
                Rename = true
            };

            var packet = Serializer.Serialize(testPacket);
            Assert.AreEqual("clist 0 test 0 0 0 0 0 0 0 0 -1.-1.-1.-1.-1.-1.-1.-1.-1.-1 0  0 0 -1.-1.-1.-1.-1.-1.-1.-1.-1.-1.-1.-1.-1.-1.-1.-1. 0 1", packet);
        }


        [TestMethod]
        public void SerializeInheritedPacket()
        {
            var testPacket = new TargetOffPacket
            {
                QuestId = 1997,
                TargetX = 57,
                TargetY = 149,
                TargetMap = 1
            };

            var packet = Serializer.Serialize(testPacket);
            Assert.AreEqual("targetoff 57 149 1 1997", packet);
        }

        [TestMethod]
        public void SerializeScriptPacketAdvance()
        {
            var testPacket = new ScriptPacket
            {
                ScriptId = 1,
                ScriptStepId = 80
            };

            var packet = Serializer.Serialize(testPacket);
            Assert.AreEqual("script 1 80", packet);
        }

        [TestMethod]
        public void SerializeFlatQuestSubPacket()
        {
            var testPacket = new QstlistPacket(new List<QuestSubPacket>
            {
                new QuestSubPacket
                {
                    QuestSlot = 5,
                    QuestId = 1500,
                    QuestLineId = 1500,
                    QuestType = QuestType.Hunt,
                    Objective1Current = 0,
                    Objective1Required = 5,
                    QuestToShowInfo = true,
                }
            });

            var packet = Serializer.Serialize(testPacket);
            Assert.AreEqual("qstlist 5.1500.1500.1.0.5.0.0.0.0.0.0.0.0.0.1", packet);
        }

        [TestMethod]
        public void SerializeQuestSubPacketWithEmptyObjectives()
        {
            var testPacket = new QstlistPacket(new List<QuestSubPacket>
            {
                new QuestSubPacket
                {
                    QuestSlot = 0,
                    QuestId = 1997,
                    QuestLineId = 1997,
                    QuestType = QuestType.GoTo,
                    QuestToShowInfo = true,
                }
            });

            var packet = Serializer.Serialize(testPacket);
            Assert.AreEqual("qstlist 0.1997.1997.19.0.0.0.0.0.0.0.0.0.0.0.1", packet);
        }

        [TestMethod]
        public void NullableReferenceInferRequiredAttribute()
        {
#pragma warning disable NosCoreNullForgiving // the test feeds the null the type forbids
            var testPacket = new QstlistPacket(null!);
#pragma warning restore NosCoreNullForgiving
            Assert.IsFalse(testPacket.IsValid);
            Assert.AreEqual("The QstlistPacket field is required.", testPacket.ValidationResult.Single().ErrorMessage);
        }

        [TestMethod]
        public void SerializeRecursiveSubPackets()
        {
            var testPacket =
                new QstiPacket(new QuestSubPacket
                {
                    QuestSlot = 5,
                    QuestId = 1500,
                    QuestLineId = 1500,
                    QuestType = QuestType.Hunt,
                    Objective1Current = 0,
                    Objective1Required = 5,
                    QuestToShowInfo = true,
                });

            var packet = Serializer.Serialize(testPacket);
            Assert.AreEqual("qsti 5.1500.1500.1.0.5.0.0.0.0.0.0.0.0.0.1", packet);
        }

        [TestMethod]
        public void SerializePacketWithNoParameters()
        {
            var testPacket = new SuccessPacket();

            var packet = Serializer.Serialize(testPacket);
            Assert.AreEqual("success", packet);
        }

        [TestMethod]
        public void SerializePacketWithCaretSpecialSeparator()
        {
            var testPacket = new MlobjlstPacket
            {
                MlobjlstSubPacket = new List<MlobjlstSubPacket?>
                {
                    new MlobjlstSubPacket()
                    {
                        MlObjSubPacket = new MlobjSubPacket()
                    },  new MlobjlstSubPacket()
                    {
                        MlObjSubPacket = new MlobjSubPacket()
                    }
                }
            };

            var packet = Serializer.Serialize(testPacket);
            Assert.AreEqual("mlobjlst 0.0.0.0.0.0.0.100.0.0 0.0.0.0.0.0.0.100.0.0", packet);
        }

        [TestMethod]
        public void MltobjListsEachPlacedObjectAsVnumSlotAndPosition()
        {
            var testPacket = new MltobjPacket
            {
                MltobjSubPacket = new List<MltobjSubPacket?>
                {
                    new() { VNum = 3117, Slot = 0, MapX = 8, MapY = 8 },
                    new() { VNum = 3101, IsLimited = true, Slot = 3, MapX = 12, MapY = 5 },
                }
            };

            var packet = Serializer.Serialize(testPacket);
            Assert.AreEqual("mltobj 3117.0.8.8 -3101.3.12.5", packet);
        }

        [TestMethod]
        public void SerializePacketWithReturnSplitter()
        {
            var testPacket = new RbrPacket
            {
                TsBasicInfo = new RbrSubPacketBasicInfo(),
                BonusRewards = new List<RbrSubPacketItem?> { new RbrSubPacketItem(), new RbrSubPacketItem(), new RbrSubPacketItem() },
                Unknown2 = 15,
                DrawRewards = new List<RbrSubPacketItem?> { new RbrSubPacketItem(), new RbrSubPacketItem(), new RbrSubPacketItem(), new RbrSubPacketItem(), new RbrSubPacketItem() },
                HighScore = new RbrSubPacketHighScore(),
                SpecialRewards = new List<RbrSubPacketItem?> { new RbrSubPacketItem(), new RbrSubPacketItem() },
                RequiredSeeds = 1,
                MinMaxLevel = new RbrSubPacketMinMaxLevel { MinLevel = 1, MaxLevel = 99 },
                Unknown = 0,
                TitleAndDescription = new RbrSubPacketTitleAndDescription
                {
                    Description = "this is a test",
                    Title = "this is another test"
                }
            };

            var packet = Serializer.Serialize(testPacket);
            Assert.AreEqual("rbr 0.0.0 0 15 1.99 1 -1.0 -1.0 -1.0 -1.0 -1.0 -1.0 -1.0 -1.0 -1.0 -1.0 0 0 0 this is another test\rthis is a test", packet);
        }


        [TestMethod]
        public void SerializeRepayMarksEmptySlotsWithMinusOne()
        {
            var testPacket = new RepayPacket
            {
                BonusRewards = new List<RepaySubPacketItem> { new RepaySubPacketItem { ItemId = 1012, Amount = 5 } }
            };

            var packet = Serializer.Serialize(testPacket);
            Assert.AreEqual("repay  1012.0.5 -1.0.0 -1.0.0 -1.0.0 -1.0.0 -1.0.0", packet);
        }

        [TestMethod]
        public void SerializeWithRemoveHeader()
        {

            var packet = Serializer.Serialize(
                new RcbListPacket
                {
                    PageIndex = 1,
                    Items = new List<RcbListPacket.RcbListElementPacket?>
                   {
                       new RcbListPacket.RcbListElementPacket
                       {
                            AuctionId = 1,
                            OwnerId = 2,
                            OwnerName = "test",
                            ItemId = 3,
                            Amount = 4,
                            IsPackage=false,
                            Price = 6,
                            MinutesLeft =7,
                            Unknown1 = 2,
                            Unknown = 9,
                            Rarity = 10 ,
                            Upgrade = 11,
                            EInfo = new EInfoNosMateHolderPacket
                            {
                                ItemVNum = 285, IsFull = true, HoldingVNum = 2105, Level = 35, Xp = 0, XpMaximum = 1000,
                                AttackLevel = 3, DefenceLevel = 2, StarRating = 4
                            }
                        },
                       new RcbListPacket.RcbListElementPacket
                       {
                           AuctionId = 1,
                           OwnerId = 2,
                           OwnerName = "test",
                           ItemId = 3,
                           Amount = 4,
                           IsPackage=false,
                           Price = 6,
                           MinutesLeft =7,
                           Unknown1 = 2,
                           Unknown = 9,
                           Rarity = 10 ,
                           Upgrade = 11,
                           EInfo = new EInfoNosMateHolderPacket { ItemVNum = 285 }
                       }
                   }
                }
            );
            Assert.AreEqual("rc_blist 1 1|2|test|3|4|0|6|7|2|9|10|11|0|0|7^285^1^2105^35^0^1000^3^2^4 1|2|test|3|4|0|6|7|2|9|10|11|0|0|7^285^0", packet);
        }

        [TestMethod]
        public void SerializeRpWithFollowUpPacket()
        {
            var packet = Serializer.Serialize(
                new RpPacket
                {
                    MapId = 2550,
                    X = 20,
                    Y = 33,
                    Packet = new UseItemPacket
                    {
                        VisualType = VisualType.Player,
                        VisualId = 0,
                        Type = PocketType.Main,
                        Slot = 1,
                        Mode = 1,
                        Parameter = 0,
                    }
                }
            );
            Assert.AreEqual("rp 2550 20 33 #u_i^1^0^1^1^1^0", packet);
        }

        [TestMethod]
        public void SerializeWithPacketAsProperty()
        {
            var packet = Serializer.Serialize(
                new DelayPacket
                {
                    Type = DelayPacketType.Locomotion,
                    Delay = 3000,
                    Packet = new UseItemPacket()
                    {
                        VisualType = VisualType.Player,
                        VisualId = 0,
                        Type = PocketType.Main,
                        Slot = 1,
                        Mode = 2,
                        Parameter = 0,
                    }
                }
            );
            Assert.AreEqual($"delay 3000 3 #u_i^1^0^1^1^2^0", packet);
        }

        [TestMethod]
        public void SerializePartnerDelayWithItsFollowUp()
        {
            var packet = Serializer.Serialize(
                new PdelayPacket
                {
                    Type = DelayPacketType.Locomotion,
                    Delay = 5000,
                    Packet = new PslPacket { Type = PslPacketType.Wear }
                }
            );
            Assert.AreEqual("pdelay 5000 3 #psl^1", packet);
        }

        [TestMethod]
        public void SerializeWithPacketAsPropertyWithNullable()
        {
            var packet = Serializer.Serialize(
                    new DlgPacket
                    {
                        YesPacket = new BiPacket
                        {
                            PocketType = PocketType.Etc,
                            Slot = 1,
                            Option = RequestDeletionType.Requested
                        },
                        NoPacket = new BiPacket
                        {
                            PocketType = PocketType.Etc,
                            Slot = 1,
                            Option = RequestDeletionType.Declined
                        },
                        Question = "test"
                    });

            Assert.AreEqual($"dlg #b_i^2^1^1 #b_i^2^1^5 test", packet);
        }

        [TestMethod]
        public void SerializeWithMultiplePacketAsProperty()
        {
            var dlgTest = new DlgPacket
            {
                Question = "question",
                NoPacket = new FinsPacket { Type = FinsPacketType.Rejected, CharacterId = 1 },
                YesPacket = new FinsPacket { Type = FinsPacketType.Accepted, CharacterId = 1 }
            };

            var packet = Serializer.Serialize(dlgTest);
            Assert.AreEqual(
                "dlg #fins^-1^1 #fins^-99^1 question",
                packet);
        }

        [TestMethod]
        public void SerializeWithNoSpecialHeader()
        {
            var dlgTest = new SayItemPacket
            {
                Message = "<SPEAKER>[Username]:{item}",
                OratorSlot = 17,
                EquipmentInfo = null,
                VisualId = 1,
                VisualType = VisualType.Player,
                IconInfo = new IconInfoPacket
                {
                    IconId = 1012
                }
            };

            var packet = Serializer.Serialize(dlgTest);
            Assert.AreEqual(
                "sayitem 1 1 17 <SPEAKER>[Username]:{item} IconInfo 1012",
                packet);
        }

        [TestMethod]
        public void SerializeOptionalFieldsAfterARequiredOneWithTheirSeparators()
        {
            var packet = Serializer.Serialize(new ServerExcListPacket
            {
                VisualType = VisualType.Player,
                VisualId = 1,
                Gold = 0,
                BankGold = 0,
                SubPackets = new List<ServerExcListSubPacket?>
                {
                    new() { ExchangeSlot = 0, PocketType = PocketType.Equipment, ItemVnum = 21, AmountOrRare = 0, Upgrade = 6 },
                    new() { ExchangeSlot = 1, PocketType = PocketType.Main, ItemVnum = 1015, AmountOrRare = 99 }
                }
            });
            Assert.AreEqual("exc_list 1 1 0 0 0.0.21.0.6 1.1.1015.99.0", packet);
        }

        [TestMethod]
        public void SerializeEmptyQuicklistSlots()
        {
            var dlgTest = new QSlotPacket
            {
                Slot = 0,
                Data = new List<QsetClientSubPacket?>
                {
                    new QsetClientSubPacket
                    {
                        Type = QSetType.Reset,
                        OriginQuickList = -1,
                        OriginQuickListSlot = -1
                    },
                    new QsetClientSubPacket
                    {
                        Type = QSetType.Reset,
                        OriginQuickList = -1,
                        OriginQuickListSlot = -1
                    }
                }
            };

            var packet = Serializer.Serialize(dlgTest);
            Assert.AreEqual(
                "qslot 0 7.-1.-1 7.-1.-1",
                packet);
        }

        // gidx exists on both sides with different shapes, and the serializer keys on the simple
        // type name, so the server one needs its own instance.
        private static readonly ISerializer ServerSerializer =
            new Serializer(new[] { typeof(ServerGidxPacket) });

        [TestMethod]
        public void SerializeGidxWithTheMembersRankAndTheBareFamilyName()
        {
            var packet = ServerSerializer.Serialize(new ServerGidxPacket
            {
                VisualType = VisualType.Player,
                VisualId = 14819755,
                FamilyId = 7752,
                FamilyRank = Game18NConstString.Familykeeper,
                FamilyName = "Testers",
                FamilyLevel = 11,
                FamilyIcons = { 0, 0, 0 }
            });

            Assert.AreEqual("gidx 1 14819755 7752.917 Testers 11 0|0|0", packet);
        }

        [TestMethod]
        public void SerializeGidxWithoutFamily()
        {
            var packet = ServerSerializer.Serialize(new ServerGidxPacket
            {
                VisualType = VisualType.Player,
                VisualId = 14883192,
                FamilyId = null,
                FamilyName = null,
                FamilyLevel = 0,
                FamilyIcons = { 0, 0, 0 }
            });

            Assert.AreEqual("gidx 1 14883192 -1 - 0 0|0|0", packet);
        }

        [TestMethod]
        public void SerializeGidxWithFamily()
        {
            var packet = ServerSerializer.Serialize(new ServerGidxPacket
            {
                VisualType = VisualType.Player,
                VisualId = 741328,
                FamilyId = 5052,
                FamilyName = "-Nemesis-",
                FamilyLevel = 7
            });

            Assert.AreEqual("gidx 1 741328 5052 -Nemesis- 7 ", packet);
        }

        [TestMethod]
        public void SerializeWithSpecialSeparator()
        {
            var dlgTest = new BlinitPacket
            {
                SubPackets = new List<BlinitSubPacket?>
                {
                    new BlinitSubPacket { RelatedCharacterId = 1, CharacterName = "test" },
                    new BlinitSubPacket { RelatedCharacterId = 2, CharacterName = "test2" }
                }
            };

            var packet = Serializer.Serialize(dlgTest);
            Assert.AreEqual(
                "blinit 1|test 2|test2",
                packet);
        }

        [TestMethod]
        public void SerializeWithSizedArray()
        {
            var mloInfoPacket = new MloInfoPacket
            {
                IsOwner = false,
                ObjectVNum = 0,
                Slot = 0,
                MinilandPoints = 0,
                LawDurability = false,
                IsFull = false,
                MinigamePoints = new MloInfoPacketSubPacket[5]
                {
                    new MloInfoPacketSubPacket(),
                    new MloInfoPacketSubPacket(),
                    new MloInfoPacketSubPacket(),
                    new MloInfoPacketSubPacket(),
                    new MloInfoPacketSubPacket(),
                }
            };

            var packet = Serializer.Serialize(mloInfoPacket);
            Assert.AreEqual(
                "mlo_info 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0",
                packet);
        }

        [TestMethod]
        public void SerializeWithOneSpecialAndOneDefaultSeparator()
        {
            var subpacket = new List<NsTeStSubPacket?>();
            var nstestpacket = new NsTestPacket
            {
                LeadingBlank = string.Empty,
                AccountName = "test",
                SubPacket = subpacket,
                SessionId = 1,
                RegionType = RegionType.EN,
            };
            var packet = Serializer.Serialize(nstestpacket);
            Assert.AreEqual("NsTeST  0 test 2 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 -99 0 1 -1:-1:-1:10000.10000.1", packet);
        }

        [TestMethod]
        public void SerializeLastIndexStringIsNotSlit()
        {
            var packet = Serializer.Serialize(new WhisperPacket
            {
                Message = "test message !"
            });
            Assert.AreEqual("/test message !", packet);
        }

        [TestMethod]
        public void SerializePacketWithStringNullReplaceByDash()
        {
            var packet = Serializer.Serialize(new CInfoPacket()
            {
                Name = "test",
                Unknown1 = null,
                GroupId = -1,
                FamilyId = 0,
                FamilyName = null,
                CharacterId = 1,
                Authority = AuthorityType.User,
                Gender = GenderType.Male,
                HairStyle = HairStyleType.HairStyleA,
                HairColor = HairColorType.DarkPurple,
                Class = CharacterClassType.Adventurer,
                Icon = 0,
                Compliment = 0,
                Morph = 0,
                Invisible = false,
                FamilyLevel = 0,
                MorphUpgrade = 0,
                ArenaWinner = false

            });
            Assert.AreEqual("c_info test - -1 0 - 1 0 0 0 0 0 0 0 0 0 0 0 0 0 -1", packet);
        }

        [TestMethod]
        public void SerializeListContainNullItem()
        {
            var packet = Serializer.Serialize(new NInvPacket()
            {
                VisualType = VisualType.Player,
                VisualId = 0,
                Unknown = 0,
                ShopKind = 0,
                Items = new List<NInvItemSubPacket?>()
                {
                    new NInvItemSubPacket()
                    {
                        Type = PocketType.Equipment,
                        Slot = 0,
                        VNum = 0,
                        RareAmount = 0,
                        UpgradeDesign = 0,
                        Price = 1
                    },
                    null,
                    new NInvItemSubPacket()
                    {
                        Type = PocketType.Equipment,
                        Slot = 2,
                        VNum = 0,
                        RareAmount = 0,
                        UpgradeDesign = 0,
                        Price = 1
                    }
                }
            });
            Assert.AreEqual("n_inv 1 0 0 0 0.0.0.0.0.1 -1 0.2.0.0.0.1", packet);
        }

        [TestMethod]
        public void GenerateInPacketIsNotCorruptedForMonster()
        {
            var mapMonsterPacket = new InPacket
            {
                VisualType = VisualType.Monster,
                Name = null,
                VisualId = 0,
                VNum = null,
                PositionX = 0,
                PositionY = 0,
                Direction = 0,
                InNonPlayerSubPacket = new InNonPlayerSubPacket
                {
                    Dialog = 0,
                    InAliveSubPacket = new InAliveSubPacket
                    {
                        Mp = 0,
                        Hp = 0
                    },
                    IsSitting = false,
                    SpawnEffect = SpawnEffectType.NoEffect
                }
            };
            var packet = Serializer.Serialize(mapMonsterPacket);
            Assert.AreEqual("in 3 - 0 0 0 0 0 0 0 0 0 -1 1 0 -1 - 0 -1 0 0 0 0 0 0 0 0 0 0 0 0 0", packet);
        }

        [TestMethod]
        public void GenerateInPacketIsNotCorruptedForNpc()
        {
            var mapNpcPacket = new InPacket
            {
                VisualType = VisualType.Npc,
                Name = null,
                VisualId = 0,
                VNum = null,
                PositionX = 0,
                PositionY = 0,
                Direction = 0,
                InNonPlayerSubPacket = new InNonPlayerSubPacket
                {
                    Dialog = 0,
                    InAliveSubPacket = new InAliveSubPacket
                    {
                        Mp = 0,
                        Hp = 0
                    },
                    IsSitting = false,
                    SpawnEffect = SpawnEffectType.NoEffect
                }
            };
            var packet = Serializer.Serialize(mapNpcPacket);
            Assert.AreEqual("in 2 - 0 0 0 0 0 0 0 0 0 -1 1 0 -1 - 0 -1 0 0 0 0 0 0 0 0 0 0 0 0 0", packet);
        }


        [TestMethod]
        public void GenerateInPacketIsNotCorruptedForItem()
        {
            var mapItem = new InPacket
            {
                VisualType = VisualType.Object,
                VisualId = 1,
                VNum = null,
                PositionX = 0,
                PositionY = 0,
                InItemSubPacket = new InItemSubPacket
                {
                    Amount = 25,
                    IsQuestRelative = false,
                    Owner = 0
                }
            };
            var packet = Serializer.Serialize(mapItem);
            Assert.AreEqual($"in 9 - {mapItem.VisualId} 0 0 {mapItem.InItemSubPacket.Amount} 0 0 0", packet);
        }

        [TestMethod]
        public void I18NargumentAreWellFormated()
        {
            var mapItem = new MsgiPacket
            {
                Type = MessageType.Center,
                Message = Game18NConstString.CurrentRemainingTime,
                Game18NArguments = { "test 123", 0 }
            };
            var packet = Serializer.Serialize(mapItem);
            Assert.AreEqual($"msgi 3 77 0 test 123 0 0 0", packet);
        }

        [TestMethod]
        public void QnamliCarriesTheAnswerPacketAndTheQuestion()
        {
            var testPacket = new QnamliPacket
            {
                Type = QnamlType.InstantCombat,
                YesPacket = new NosCore.Packets.ClientPackets.UI.GuriPacket { Type = GuriPacketType.EventInWaiting },
                Question = Game18NConstString.JoinInstantCombatQuestion,
            };

            var packet = Serializer.Serialize(testPacket);
            Assert.AreEqual("qnamli 1 #guri^506 379 0 0 0", packet);
        }

        [TestMethod]
        public void OpeningTheInstantCombatQuestionIsAValidGuri()
        {
            var deserializer = new Deserializer(new[] { typeof(NosCore.Packets.ClientPackets.UI.GuriPacket) });

            var packet = (NosCore.Packets.ClientPackets.UI.GuriPacket)deserializer.Deserialize("guri 508");

            Assert.IsTrue(packet.IsValid);
            Assert.AreEqual(GuriPacketType.InstantCombatQuestionOpened, packet.Type);
            Assert.IsNull(packet.Argument);
        }

        [TestMethod]
        [DataRow("guri 40", GuriPacketType.ReplayAct1Scene)]
        [DataRow("guri 41", GuriPacketType.ReplayAct2Scene)]
        [DataRow("guri 42", GuriPacketType.ReplayAct3Scene)]
        [DataRow("guri 43", GuriPacketType.ReplayAct4Scene)]
        [DataRow("guri 44", GuriPacketType.ReplayAct5Scene)]
        public void ReplayingAnActSceneIsAValidGuri(string line, GuriPacketType type)
        {
            var deserializer = new Deserializer(new[] { typeof(NosCore.Packets.ClientPackets.UI.GuriPacket) });

            var packet = (NosCore.Packets.ClientPackets.UI.GuriPacket)deserializer.Deserialize(line);

            Assert.IsTrue(packet.IsValid);
            Assert.AreEqual(type, packet.Type);
            Assert.AreEqual(line, Serializer.Serialize(packet));
        }

        [TestMethod]
        public void I18NargumentAreWellFormatedWithLength()
        {
            var mapItem = new SayiPacket
            {
                VisualId = 0,
                Type = SayColorType.Blue,
                Message = Game18NConstString.IceBreakerWillStartForLevels,
                Game18NArguments = { 1, 2 }
            };
            var packet = Serializer.Serialize(mapItem);
            Assert.AreEqual($"sayi 0 0 6 363 0 1 2 0 0", packet);
        }


        [TestMethod]
        public void GenerateGidxPacketIsNotCorrupted()
        {
            var characterTest = new GidxPacket
            {
                VisualType = VisualType.Player,
                VisualId = 1,
                FamilyId = 1337,
                FamilyName = "FAMILY_NAME",
                FamilyCustomRank = "NONE",
                FamilyLevel = 10,
                FamilyIcons = new List<bool> { false, false, false }
            };
            var packet = Serializer.Serialize(characterTest);
            Assert.AreEqual(
                $"gidx 1 1 1337 FAMILY_NAME NONE 10 0|0|0",
                packet);
        }


        [TestMethod]
        public void GenerateInPacketIsNotCorruptedForCharacter()
        {
            var characterTest = CharacterInPacket();
            var packet = Serializer.Serialize(characterTest);
            Assert.AreEqual(
                "in 1 characterTest - 0 0 0 0 2 0 0 0 0 -1.-1.-1.-1.-1.-1.-1.-1.-1.-1.-1 0 0 0 -1 0 0 0 0 0 0 0 0 -1 - 1 0 0 0 0 1 0 0|0|0 0 0 10 0 0",
                packet);
        }

        [TestMethod]
        public void SerializeInPacketCarriesTheAct4Faction()
        {
            var characterTest = CharacterInPacket(InFactionType.Demon);
            Assert.AreEqual(
                "in 1 characterTest - 0 0 0 0 2 0 0 0 0 -1.-1.-1.-1.-1.-1.-1.-1.-1.-1.-1 0 0 0 -1 0 0 0 0 0 0 0 0 -1 - 1 0 0 4 0 1 0 0|0|0 0 0 10 0 0",
                Serializer.Serialize(characterTest));
        }

        [TestMethod]
        public void SerializeInPacketCarriesAMountMorph()
        {
            var characterTest = CharacterInPacket();
            characterTest.InCharacterSubPacket.NotNull().Morph = 2369;
            Assert.AreEqual(
                "in 1 characterTest - 0 0 0 0 2 0 0 0 0 -1.-1.-1.-1.-1.-1.-1.-1.-1.-1.-1 0 0 0 -1 0 0 0 0 0 2369 0 0 -1 - 1 0 0 0 0 1 0 0|0|0 0 0 10 0 0",
                Serializer.Serialize(characterTest));
        }

        private static InPacket CharacterInPacket(InFactionType faction = InFactionType.None)
        {
            return new InPacket
            {
                VisualType = VisualType.Player,
                Name = "characterTest",
                VNum = null,
                VisualId = 0,
                PositionX = 0,
                PositionY = 0,
                Direction = 0,
                InCharacterSubPacket = new InCharacterSubPacket
                {
                    Authority = AuthorityType.GameMaster,
                    Gender = 0,
                    HairStyle = 0,
                    HairColor = 0,
                    Class = CharacterClassType.Adventurer,
                    Equipment = new InEquipmentSubPacket(),
                    InAliveSubPacket = new InAliveSubPacket
                    {
                        Hp = 0,
                        Mp = 0
                    },
                    IsSitting = false,
                    GroupId = null,
                    Fairy = 0,
                    FairyElement = 0,
                    FairyBooster = false,
                    FairyMorph = 0,
                    HideSummonCircle = false,
                    Morph = 0,
                    WeaponUpgradeRareSubPacket = new UpgradeRareSubPacket(),
                    ArmorUpgradeRareSubPacket = new UpgradeRareSubPacket(),
                    FamilySubPacket = null,
                    FamilyName = null,
                    ReputIco = 1,
                    Invisible = false,
                    MorphUpgrade = 0,
                    Faction = faction,
                    MorphUpgrade2 = 0,
                    Level = 1,
                    FamilyLevel = 0,
                    ArenaWinner = false,
                    FamilyIcons = new List<byte> { 0, 0, 0 },
                    Compliment = 0,
                    Size = 10,
                    HeroLevel = 0,
                    Title = 0
                }
            };
        }

        [TestMethod]
        public void SerializeAtPacketMatchesTrace()
        {
            var p = new AtPacket
            {
                CharacterId = 116489,
                MapId = 1,
                PositionX = 76,
                PositionY = 114,
                Direction = 2,
                Unknown1 = 0,
                Music = 0,
                MapType = MapType.Normal,
                Unknown3 = -1,
                Unknown4 = 0,
                Unknown5 = 0
            };
            Assert.AreEqual("at 116489 1 76 114 2 0 0 1 -1 0 0", Serializer.Serialize(p));
        }

        [TestMethod]
        public void SerializeTimeSpaceRoomAtPacketMatchesTrace()
        {
            var p = new AtPacket
            {
                CharacterId = 116489,
                MapId = 4101,
                PositionX = 14,
                PositionY = 28,
                Direction = 2,
                Music = 50,
                MapType = MapType.TimeSpace,
                Unknown3 = -1
            };
            Assert.AreEqual("at 116489 4101 14 28 2 0 50 2 -1 0 0", Serializer.Serialize(p));
        }

        [TestMethod]
        public void SerializeLevPacketMatchesTrace()
        {
            var p = new LevPacket
            {
                Level = 2,
                LevelXp = 60,
                JobLevel = 1,
                JobLevelXp = 720,
                XpLoad = 840,
                JobXpLoad = 2200,
                Reputation = 0,
                SkillCp = 2,
                HeroXp = 0,
                HeroLevel = 0,
                HeroXpLoad = 1,
                Unknown = 0
            };
            Assert.AreEqual("lev 2 60 1 720 840 2200 0 2 0 0 1 0", Serializer.Serialize(p));
        }

        [TestMethod]
        public void SerializeEventbPacketHasNoDuplicateIndices()
        {
            var p = new EventbPacket
            {
                SealedVesselEventIsActive = true,
                IncreaseExperienceEarned = 3,
                IncreaseGoldEarned = 7
            };
            var wire = Serializer.Serialize(p);
            Assert.AreEqual("evtb 0 0 0 0 0 1 3 7 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0", wire);
        }

        [TestMethod]
        public void SerializeScPStcPacketMatchesTrace()
        {
            var p = new ScPStcPacket { ExtraPetPages = 0, ExtraPartnerSlots = 0 };
            Assert.AreEqual("sc_p_stc 0 0", Serializer.Serialize(p));
        }

        [TestMethod]
        public void SerializeBfePacketUsesUnderscoreHeader()
        {
            var p = new BfePacket
            {
                VisualType = VisualType.Player,
                VisualId = 11396565,
                CardId = 4002,
                RemainingTime = 0
            };
            Assert.AreEqual("bf_e 1 11396565 4002 0", Serializer.Serialize(p));
        }

        [TestMethod]
        public void SerializeMallPacketMatchesTrace()
        {
            Assert.AreEqual("mall 50", Serializer.Serialize(new MallPacket { State = 50 }));
        }

        [TestMethod]
        public void SerializeFtptPacketMatchesTrace()
        {
            Assert.AreEqual("ftpt -1", Serializer.Serialize(new FtptPacket { Type = -1 }));
        }

        [TestMethod]
        public void SerializeScpIndicatorPacketMatchesTrace()
        {
            Assert.AreEqual("scp 1", Serializer.Serialize(new ScpIndicatorPacket { IsDraining = true }));
        }

        [TestMethod]
        public void SerializeEsfPacketMatchesTrace()
        {
            Assert.AreEqual("esf 4", Serializer.Serialize(new EsfPacket { Event = EsfEventType.AsgobasInstantCombat }));
        }

        [TestMethod]
        public void SerializeSopenPacketMatchesTrace()
        {
            Assert.AreEqual("sopen 1", Serializer.Serialize(new SopenPacket { Type = 1 }));
        }

        [TestMethod]
        public void SerializeStbmPacketMatchesTrace()
        {
            Assert.AreEqual("stbm -3", Serializer.Serialize(new StbmPacket { Values = [-3] }));
        }

        [TestMethod]
        public void SerializeMinipetPacketMatchesTrace()
        {
            var p = new MinipetPacket { VisualType = VisualType.Player, VisualId = 116489, MiniPetVNum = null };
            Assert.AreEqual("minipet 1 116489 -1", Serializer.Serialize(p));
        }

        [TestMethod]
        public void SerializePetsrPacketNamesTheSlotThatIsReady()
        {
            Assert.AreEqual("petsr 1", Serializer.Serialize(new PetsrPacket { Slot = 1 }));
            Assert.AreEqual("petsr -1", Serializer.Serialize(new PetsrPacket { Slot = -1 }));
        }

        [TestMethod]
        public void SerializePetskiPacketMatchesTrace()
        {
            Assert.AreEqual(
                "petski 790 -1 -1",
                Serializer.Serialize(new PetskiPacket
                {
                    FirstSkillVNum = 790,
                    SecondSkillVNum = -1,
                    ThirdSkillVNum = -1,
                }));
        }

        [TestMethod]
        public void SerializeDpskiPacketMatchesTrace()
        {
            Assert.AreEqual("dpski 1", Serializer.Serialize(new DpskiPacket { State = 1 }));
        }

        [TestMethod]
        public void SerializeRaidopenPacketMatchesTrace()
        {
            Assert.AreEqual("raidopen", Serializer.Serialize(new RaidopenPacket()));
        }

        [TestMethod]
        public void SerializeCInfoResetPacketMatchesTrace()
        {
            Assert.AreEqual("c_info_reset", Serializer.Serialize(new CInfoResetPacket()));
        }

        [TestMethod]
        public void SerializeEffTPacketMatchesTrace()
        {
            var p = new EffTPacket
            {
                VisualType = VisualType.Npc,
                VisualId = 1095824,
                TargetVisualType = VisualType.Player,
                TargetVisualId = 14267,
                EffectId = 4766
            };
            Assert.AreEqual("eff_t 2 1095824 1 14267 4766", Serializer.Serialize(p));
        }

        [TestMethod]
        public void SerializeEffObPacketMatchesTrace()
        {
            Assert.AreEqual("eff_ob  -1 -1 0 4269", Serializer.Serialize(new EffObPacket { EffectId = 4269 }));
        }

        [TestMethod]
        public void SerializeRankCoolPacketMatchesTrace()
        {
            var p = new RankCoolPacket { Unknown1 = 0, Unknown2 = 0, Cooldown = 18000 };
            Assert.AreEqual("rank_cool 0 0 18000", Serializer.Serialize(p));
        }

        [TestMethod]
        public void SerializePetCool2PacketMatchesTrace()
        {
            var p = new PetCool2Packet { ExtraSpace = string.Empty, Cooldown1 = 0, Cooldown2 = 0, Cooldown3 = 0 };
            Assert.AreEqual("pet_cool2  0 0 0", Serializer.Serialize(p));
        }

        [TestMethod]
        public void SerializeCtlPacketMatchesTrace()
        {
            var p = new CtlPacket { Type = VisualType.Npc, PetId = 1454169, Action = 3, Unknown = 0 };
            Assert.AreEqual("ctl 2 1454169 3 0", Serializer.Serialize(p));
        }

        [TestMethod]
        public void SerializeStpmPacketMatchesTrace()
        {
            var p = new StpmPacket();
            Assert.AreEqual("stpm 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0", Serializer.Serialize(p));
        }

        [TestMethod]
        public void SerializeClinitPacketMatchesTrace()
        {
            var p = new ClinitPacket
            {
                SubPackets = new List<ClinitSubPacket?>
                {
                    new() { CharacterId = 14531, Level = 94, HeroLevel = 0, Compliment = 396, CharacterName = "Raizen°" },
                    new() { CharacterId = 3011, Level = 99, HeroLevel = 0, Compliment = 346, CharacterName = "Thanos" }
                }
            };
            Assert.AreEqual("clinit 14531|94|0|396|Raizen° 3011|99|0|346|Thanos", Serializer.Serialize(p));
        }

        [TestMethod]
        public void SerializeFlinitPacketMatchesTrace()
        {
            var p = new FlinitPacket
            {
                SubPackets = new List<FlinitSubPacket?>
                {
                    new() { CharacterId = 5177016, Level = 99, HeroLevel = 99, Reputation = 24862442, CharacterName = "Claw" }
                }
            };
            Assert.AreEqual("flinit 5177016|99|99|24862442|Claw", Serializer.Serialize(p));
        }

        [TestMethod]
        public void SerializeKdlinitPacketMatchesTrace()
        {
            var p = new KdlinitPacket
            {
                SubPackets = new List<KdlinitSubPacket?>
                {
                    new() { CharacterId = 26277, Level = 93, HeroLevel = 0, Act4Points = 261238, CharacterName = "______________" }
                }
            };
            Assert.AreEqual("kdlinit 26277|93|0|261238|______________", Serializer.Serialize(p));
        }

        [TestMethod]
        public void SerializeSkyinitPacketMatchesTrace()
        {
            var p = new SkyinitPacket
            {
                Type = 0,
                SubPackets = new List<SkyinitSubPacket?>
                {
                    new() { CharacterId = 9650, Level = 99, HeroLevel = 0, Points = 27332, CharacterName = "Gemstone" }
                }
            };
            Assert.AreEqual("skyinit 0 9650|99|0|27332|Gemstone", Serializer.Serialize(p));
        }

        [TestMethod]
        public void SerializeStpPacketMatchesTrace()
        {
            var p = new StpPacket
            {
                SubPackets = new List<StpSubPacket?>
                {
                    new() { SkillId = 0, Rank1 = 1, Rank2 = 1, Unknown = -1 },
                    new() { SkillId = 1, Rank1 = 1, Rank2 = 1, Unknown = -1 },
                    new() { SkillId = 2, Rank1 = 1, Rank2 = 1, Unknown = -1 }
                }
            };
            Assert.AreEqual("stp 0 1 1 -1 1 1 1 -1 2 1 1 -1", Serializer.Serialize(p));
        }

        [TestMethod]
        public void SerializeStp2PacketMatchesTrace()
        {
            var p = new Stp2Packet
            {
                SubPackets = new List<StpSubPacket?>
                {
                    new() { SkillId = 784, Rank1 = 3, Rank2 = 3, Unknown = -1 }
                }
            };
            Assert.AreEqual("stp2 784 3 3 -1", Serializer.Serialize(p));
        }

        [TestMethod]
        public void SerializeTbfPacketMatchesTrace()
        {
            var p = new TbfPacket
            {
                ExtraSpace = string.Empty,
                SubPackets = new List<TbfSubPacket?>
                {
                    new() { Major = 1, Minor = 0 },
                    new() { Major = 2, Minor = 0 },
                    new() { Major = 3, Minor = 0 },
                    new() { Major = 4, Minor = 0 },
                    new() { Major = 5, Minor = 0 }
                }
            };
            Assert.AreEqual("tbf  1.0 2.0 3.0 4.0 5.0", Serializer.Serialize(p));
        }

        [TestMethod]
        public void SerializeQrPacketMatchesTrace()
        {
            var p = new QrPacket
            {
                Reward1Type = QuestRewardType.WearItem,
                Reward1Data = 13,
                Reward1Amount = 1,
                QuestId = 1500
            };
            Assert.AreEqual("qr 8 13 1 0 0 0 0 0 0 0 0 0 1500", Serializer.Serialize(p));
        }

        [TestMethod]
        public void SerializeSqstPacketMatchesTrace()
        {
            var p = new SqstPacket { ExtraSpace = string.Empty, Type = 0, Bitmap = "0000" };
            Assert.AreEqual("sqst  0 0000", Serializer.Serialize(p));
        }

        [TestMethod]
        [DataRow(PocketType.Mount, (byte)9)]
        [DataRow(PocketType.Raid, (byte)10)]
        public void SerializeInvPacketWithExtendedPocketTypesIsValid(PocketType type, byte expectedWireValue)
        {
            var packet = new InvPacket
            {
                Type = type,
                IvnSubPackets = new List<IvnSubPacket>()
            };

            Assert.IsTrue(packet.IsValid, string.Join("; ",
                packet.ValidationResult.Select(v => $"{string.Join(",", v.MemberNames)}: {v.ErrorMessage}")));
            Assert.AreEqual($"inv {expectedWireValue} ", Serializer.Serialize(packet));
        }

        [TestMethod]
        public void SerializeIvnPacketWithClearedSlotUsesZeroVNum()
        {
            var packet = new IvnPacket
            {
                Type = PocketType.Equipment,
                IvnSubPackets = new List<IvnSubPacket>
                {
                    new() { Slot = 19 }
                }
            };

            Assert.AreEqual("ivn 0 19.0.0.0.0.0.0", Serializer.Serialize(packet));
        }

        [TestMethod]
        public void SerializeIvnPacketWithPopulatedEquipmentSlotMatchesTrace()
        {
            var packet = new IvnPacket
            {
                Type = PocketType.Equipment,
                IvnSubPackets = new List<IvnSubPacket>
                {
                    new() { Slot = 20, VNum = 4998 }
                }
            };

            Assert.AreEqual("ivn 0 20.4998.0.0.0.0.0", Serializer.Serialize(packet));
        }

        [TestMethod]
        public void SerializeInPacketForItemPutsOwnerAfterUnknownZero()
        {
            var packet = new InPacket
            {
                VisualType = VisualType.Object,
                VNum = "1046",
                VisualId = 6467573,
                PositionX = 52,
                PositionY = 154,
                InItemSubPacket = new InItemSubPacket
                {
                    Amount = 10,
                    IsQuestRelative = false,
                    Unknown = 0,
                    Owner = 14643732
                }
            };

            Assert.AreEqual("in 9 1046 6467573 52 154 10 0 0 14643732", Serializer.Serialize(packet));
        }

        [TestMethod]
        public void SerializeMlistPacketMatchesTrace()
        {
            var packet = new MlistPacket
            {
                ItemVNums = new List<short> { 2131, 2132, 2133, 2134 }
            };

            Assert.AreEqual("m_list 2 2131 2132 2133 2134 -100", Serializer.Serialize(packet));
        }

        [TestMethod]
        public void AWindowThatKeepsOrRollsOptionsSaysSoBeforeTheEndOfItsList()
        {
            var packet = new MlistPacket
            {
                ItemVNums = new List<short> { 4449, 4452 },
                Buttons = MlistButtons.KeepOrRandomOptions
            };

            Assert.AreEqual("m_list 2 4449 4452 999 -100", Serializer.Serialize(packet));
        }

        [TestMethod]
        public void SerializeMlistMaterialsPacketMatchesTrace()
        {
            var packet = new MlistMaterialsPacket
            {
                Amount = 10,
                Materials = new List<MlistMaterialSubPacket>
                {
                    new() { VNum = 2029, Amount = 10 },
                    new() { VNum = 2097, Amount = 10 },
                    new() { VNum = 2102, Amount = 30 }
                }
            };

            Assert.AreEqual("m_list 3 10 2029 10 2097 10 2102 30 -1", Serializer.Serialize(packet));
        }

        [TestMethod]
        public void SerializeMlistExchangePacketMatchesTrace()
        {
            var packet = new MlistExchangePacket
            {
                ItemVNums = new List<short> { 2351, 2379, 2380, 1878 }
            };

            Assert.AreEqual("m_list 4 2351 2379 2380 1878 -100", Serializer.Serialize(packet));
        }

        [TestMethod]
        public void SerializeMlistExchangeCostPacketMatchesTrace()
        {
            var packet = new MlistExchangeCostPacket
            {
                Amount = 1,
                Materials = new List<MlistMaterialSubPacket> { new() { VNum = 1874, Amount = 20 } }
            };

            Assert.AreEqual("m_list 5 1 1874 20 -1", Serializer.Serialize(packet));
        }

        [TestMethod]
        public void SerializeCInfoPacketWithTheMembersRankAndTheBareFamilyName()
        {
            var packet = Serializer.Serialize(new CInfoPacket
            {
                Name = "Me",
                GroupId = -1,
                FamilyId = 5052,
                FamilyRank = Game18NConstString.Member,
                FamilyName = "-Nemesis-",
                CharacterId = 1,
                Authority = AuthorityType.User,
                Gender = GenderType.Male,
                HairStyle = HairStyleType.HairStyleA,
                HairColor = HairColorType.DarkPurple,
                Class = CharacterClassType.Adventurer
            });

            Assert.AreEqual("c_info Me - -1 5052.918 -Nemesis- 1 0 0 0 0 0 0 0 0 0 0 0 0 0 -1", packet);
        }

        [TestMethod]
        public void SerializeCInfoPacketWithACostumeScrollMorph()
        {
            var packet = Serializer.Serialize(new CInfoPacket
            {
                Name = "Me",
                GroupId = -1,
                FamilyId = -1,
                CharacterId = 1,
                Morph = 1_005_076,
            });

            Assert.AreEqual("c_info Me - -1 -1 - 1 0 0 0 0 0 0 0 1005076 0 0 0 0 0 -1", packet);
        }

        [TestMethod]
        public void DeserializeCInfoPacketWithACostumeScrollMorph()
        {
            var deserializer = new Deserializer(new[] { typeof(CInfoPacket) });
            var packet = (CInfoPacket)deserializer.Deserialize("c_info Me - -1 -1 - 1 0 0 0 0 0 0 0 1005076 0 0 0 0 0 -1");

            Assert.AreEqual(1_005_076, packet.Morph);
        }

        [TestMethod]
        public void SerializeFStashAllPacketWritesEveryItemField()
        {
            var packet = new FStashAllPacket
            {
                WarehouseSize = 21,
                Items = new List<WarehouseSubPacket>
                {
                    new() { Slot = 0, VNum = 5920, Type = PocketType.Main, Amount = 23 },
                    new() { Slot = 4, VNum = 2188, Type = PocketType.Etc, Amount = 20 }
                }
            };

            Assert.AreEqual("f_stash_all 21 0.5920.1.23.0.0.0.0 4.2188.2.20.0.0.0.0", Serializer.Serialize(packet));
        }
    }
}
