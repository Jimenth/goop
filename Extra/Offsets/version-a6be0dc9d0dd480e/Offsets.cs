/*
 * Github: https://git.jonah.cool/jonah/roblox-dumper
 * Roblox Version: version-a6be0dc9d0dd480e
 * Time Taken: 5875 ms (5.875000 seconds)
 * Total Offsets: 315
 */

using System;

namespace RobloxOffsets
{
    public static class Metadata
    {
        public const string RobloxVersion = "version-a6be0dc9d0dd480e";
    }

    public static class AirProperties
    {
        public const ulong AirDensity = 0x18;
        public const ulong GlobalWind = 0x3C;
    }

    public static class Atmosphere
    {
        public const ulong Color = 0xA0;
        public const ulong Decay = 0xAC;
        public const ulong Density = 0xB8;
        public const ulong Glare = 0xBC;
        public const ulong Haze = 0xC0;
        public const ulong Offset = 0xC4;
    }

    public static class BasePart
    {
        public const ulong CastShadow = 0x120;
        public const ulong Color3 = 0x11C;
        public const ulong Locked = 0x121;
        public const ulong Massless = 0x122;
        public const ulong Primitive = 0x178;
        public const ulong Reflectance = 0xF4;
        public const ulong Shape = 0x1C0;
        public const ulong Transparency = 0x118;
    }

    public static class BloomEffect
    {
        public const ulong Intensity = 0xA0;
        public const ulong Size = 0xA4;
        public const ulong Threshold = 0xA8;
    }

    public static class CachedItem
    {
        public const ulong FileMeshData = 0x40;
    }

    public static class Camera
    {
        public const ulong CFrame = 0xC0;
        public const ulong CameraSubject = 0xB0;
        public const ulong FieldOfView = 0x128;
        public const ulong Position = 0xE4;
        public const ulong Rotation = 0xC0;
        public const ulong ViewportInt16 = 0x284;
        public const ulong ViewportSize = 0x2C4;
    }

    public static class CharacterMesh
    {
        public const ulong BaseTextureId = 0xB0;
        public const ulong BodyPart = 0x130;
        public const ulong MeshId = 0xE0;
        public const ulong OverlayTextureId = 0x110;
    }

    public static class ClassDescriptor
    {
        public const ulong ClassName = 0x8;
        public const ulong Creator = 0x240;
        public const ulong EventDescriptors = 0x88;
        public const ulong FunctionDescriptors = 0xD0;
        public const ulong PropertyDescriptors = 0x40;
    }

    public static class Creator
    {
        public const ulong MapEnd = 0x878E460;
        public const ulong MapStart = 0x878E458;
    }

    public static class DataModel
    {
        public const ulong CreatorId = 0x190;
        public const ulong GameId = 0x198;
        public const ulong GameLoaded = 0x5B8;
        public const ulong JobId = 0x108;
        public const ulong PlaceId = 0x1A0;
        public const ulong ServerIP = 0x5A0;
        public const ulong Workspace = 0x168;
    }

    public static class Descriptor
    {
        public const ulong Name = 0x8;
    }

    public static class FakeDataModel
    {
        public const ulong Pointer = 0x8F87688;
        public const ulong RealDataModel = 0x1F8;
    }

    public static class FileMeshData
    {
        public const ulong AabbMax = 0x18C;
        public const ulong AabbMin = 0x180;
        public const ulong Faces = 0x30;
        public const ulong FacesEnd = 0x38;
        public const ulong Vertices = 0x0;
        public const ulong VerticesEnd = 0x8;
    }

    public static class Fire
    {
        public const ulong FireProximityPrompt = 0x35D9900;
    }

    public static class FunctionDescriptor
    {
        public const ulong Function = 0x80;
    }

    public static class Functions
    {
        public const ulong FindPartOnRay = 0xFFFF815CA17EB010;
        public const ulong FindPartOnRayWithIgnoreList = 0xFFFF815CA17EB1D0;
        public const ulong FindPartOnRayWithWhitelist = 0xFFFF815CA19B21F0;
        public const ulong FireServer = 0xFFFF815CA1962790;
        public const ulong Print = 0x1C98240;
        public const ulong Raycast = 0xFFFF815CA19B2C70;
        public const ulong SetParent = 0xCEDCE0;
        public const ulong SetParentInternal = 0x1CE3BD0;
        public const ulong Shapecast = 0xFFFF815CA1927E20;
    }

    public static class GuiBase2D
    {
        public const ulong AbsolutePosition = 0xF0;
        public const ulong AbsoluteRotation = 0xD0;
        public const ulong AbsoluteSize = 0xFC;
    }

    public static class GuiObject
    {
        public const ulong Active = 0x340;
        public const ulong AnchorPoint = 0x2F0;
        public const ulong AutomaticSize = 0x2F8;
        public const ulong BackgroundColor3 = 0x2D8;
        public const ulong BackgroundTransparency = 0x2FC;
        public const ulong BorderColor3 = 0x2E4;
        public const ulong BorderMode = 0x300;
        public const ulong BorderSizePixel = 0x304;
        public const ulong ClipsDescendants = 0x341;
        public const ulong GuiState = 0x310;
        public const ulong Interactable = 0x343;
        public const ulong LayoutOrder = 0x314;
        public const ulong Position = 0x2A8;
        public const ulong Rotation = 0xD0;
        public const ulong Selectable = 0x344;
        public const ulong SelectionOrder = 0x330;
        public const ulong Size = 0x2C8;
        public const ulong SizeConstraint = 0x338;
        public const ulong Visible = 0x345;
        public const ulong ZIndex = 0x33C;
    }

    public static class Highlight
    {
        public const ulong Adornee = 0xA0;
        public const ulong DepthMode = 0xC8;
        public const ulong Enabled = 0xDC;
        public const ulong FillColor = 0xB0;
        public const ulong FillTransparency = 0xCC;
        public const ulong OutlineColor = 0xBC;
        public const ulong OutlineTransparency = 0xD4;
    }

    public static class HopperBin
    {
        public const ulong BinType = 0x458;
    }

    public static class Humanoid
    {
        public const ulong AutoJumpEnabled = 0x1CC;
        public const ulong AutoRotate = 0x1CD;
        public const ulong AutomaticScalingEnabled = 0x1CE;
        public const ulong BreakJointsOnDeath = 0x1D0;
        public const ulong CameraOffset = 0x110;
        public const ulong DisplayDistanceType = 0x174;
        public const ulong EvaluateStateMachine = 0x1D1;
        public const ulong Health = 0x184;
        public const ulong HealthDisplayDistance = 0x17C;
        public const ulong HealthDisplayType = 0x180;
        public const ulong HipHeight = 0x188;
        public const ulong JumpHeight = 0x198;
        public const ulong JumpPower = 0x19C;
        public const ulong MaxHealth = 0x1A0;
        public const ulong MaxSlopeAngle = 0x1A4;
        public const ulong NameDisplayDistance = 0x1A8;
        public const ulong NameOcclusion = 0x1AC;
        public const ulong RequiresNeck = 0x1D6;
        public const ulong RigType = 0x1B8;
        public const ulong SeatPart = 0xF0;
        public const ulong Sit = 0x1D7;
        public const ulong TargetPoint = 0x140;
        public const ulong UseJumpPower = 0x1D9;
        public const ulong WalkSpeed = 0x1C8;
        public const ulong WalkSpeedCheck = 0x39C;
        public const ulong WalkToPoint = 0x158;
    }

    public static class ICreator
    {
        public const ulong Create = 0x0;
    }

    public static class Instance
    {
        public const ulong ChildrenEnd = 0x8;
        public const ulong ChildrenStart = 0x70;
        public const ulong ClassDescriptor = 0x18;
        public const ulong Name = 0x0;
        public const ulong NameContainer = 0x68;
        public const ulong Parent = 0x60;
    }

    public static class Lighting
    {
        public const ulong Ambient = 0xB8;
        public const ulong Atmosphere = 0x1C8;
        public const ulong Brightness = 0x100;
        public const ulong ClockTime = 0xB0;
        public const ulong ColorShift_Bottom = 0xC4;
        public const ulong ColorShift_Top = 0xD0;
        public const ulong EnvironmentDiffuseScale = 0x104;
        public const ulong EnvironmentSpecularScale = 0x108;
        public const ulong ExposureCompensation = 0x10C;
        public const ulong FogColor = 0xDC;
        public const ulong FogEnd = 0x114;
        public const ulong FogStart = 0x118;
        public const ulong OutdoorAmbient = 0xE8;
        public const ulong ShadowSoftness = 0x128;
        public const ulong Sky = 0x1B8;
    }

    // these are in the lighting service
    public static class LightingParameters
    {
        public const ulong GeographicLatitude = 0x11C;
        public const ulong LightColor = 0x14C;
        public const ulong LightDirection = 0x158;
        public const ulong SkyAmbient = 0x140;
        public const ulong SkyAmbient2 = 0x120;
        public const ulong Source = 0x164;
        public const ulong TrueMoonPosition = 0x174;
        public const ulong TrueSunPosition = 0x168;
    }

    public static class LruHolder
    {
        public const ulong MemEnforcedLRUCache = 0x20;
    }

    public static class LruNode
    {
        public const ulong CachedItem = 0x40;
        public const ulong MeshId = 0x10;
        public const ulong Next = 0x0;
    }

    public static class MaterialColors
    {
        public const ulong Asphalt = 0x30;
        public const ulong Basalt = 0x27;
        public const ulong Brick = 0xF;
        public const ulong Cobblestone = 0x33;
        public const ulong Concrete = 0xC;
        public const ulong CrackedLava = 0x2D;
        public const ulong Glacier = 0x1B;
        public const ulong Grass = 0x6;
        public const ulong Ground = 0x2A;
        public const ulong Ice = 0x36;
        public const ulong LeafyGrass = 0x39;
        public const ulong Limestone = 0x3F;
        public const ulong Mud = 0x24;
        public const ulong Pavement = 0x42;
        public const ulong Rock = 0x18;
        public const ulong Salt = 0x3C;
        public const ulong Sand = 0x12;
        public const ulong Sandstone = 0x21;
        public const ulong Slate = 0x9;
        public const ulong Snow = 0x1E;
        public const ulong WoodPlanks = 0x15;
    }

    public static class MemEnforcedLRUCache
    {
        public const ulong Head = 0x8;
    }

    public static class MeshContentProvider
    {
        public const ulong LruHolder = 0xC0;
    }

    public static class MeshPart
    {
        public const ulong MeshId = 0x310;
        public const ulong TextureId = 0x340;
    }

    public static class Model
    {
        public const ulong PrimaryPart = 0x248;
        public const ulong Scale = 0x134;
    }

    public static class Player
    {
        public const ulong AccountAge = 0x384;
        public const ulong Character = 0x2C0;
        public const ulong DisplayName = 0x120;
        public const ulong HealthDisplayDistance = 0x3C0;
        public const ulong LocaleId = 0x760;
        public const ulong NameDisplayDistance = 0x3D0;
        public const ulong Team = 0x300;
        public const ulong TeamColor = 0x3D8;
        public const ulong UserId = 0xB8;
    }

    public static class Players
    {
        public const ulong LocalPlayer = 0x118;
    }

    public static class Primitive
    {
        public const ulong AssemblyAngularVelocity = 0xEC;
        public const ulong AssemblyLinearVelocity = 0xE0;
        public const ulong CFrame = 0x34;
        public const ulong Material = 0x256;
        public const ulong Orientation = 0x34;
        public const ulong Part = 0x220;
        public const ulong Position = 0x58;
        public const ulong PrimitiveFlags = 0x1BE;
        public const ulong Rotation = 0x34;
        public const ulong Size = 0x58;
    }

    public static class PrimitiveFlags
    {
        public const ulong Anchored = 0x2;
        public const ulong CanCollide = 0x8;
        public const ulong CanQuery = 0x20;
        public const ulong CanTouch = 0x10;
    }

    public static class PropertyDescriptor
    {
        public const ulong GetSetImpl = 0xB8;
        public const ulong TType = 0x70;
    }

    public static class ProximityPrompt
    {
        public const ulong ActionText = 0x98;
        public const ulong Enabled = 0x11E;
        public const ulong HoldDuration = 0x108;
        public const ulong KeyboardKeyCode = 0x10C;
        public const ulong MaxActivationDistance = 0x110;
        public const ulong ObjectText = 0xB8;
        public const ulong RequiresLineOfSight = 0x11F;
    }

    public static class RenderView
    {
        public const ulong DeviceD3D11 = 0x10;
        public const ulong LightingValid = 0x278;
        public const ulong SkyboxValid = 0x28D;
    }

    public static class Seat
    {
        public const ulong Occupant = 0x200;
    }

    public static class Sky
    {
        public const ulong MoonAngularSize = 0x22C;
        public const ulong MoonTextureId = 0xB0;
        public const ulong SkyboxBk = 0xE0;
        public const ulong SkyboxDn = 0x110;
        public const ulong SkyboxFt = 0x140;
        public const ulong SkyboxLf = 0x170;
        public const ulong SkyboxOrientation = 0x220;
        public const ulong SkyboxRt = 0x1A0;
        public const ulong SkyboxUp = 0x1D0;
        public const ulong StarCount = 0x230;
        public const ulong SunAngularSize = 0x234;
        public const ulong SunTextureId = 0x200;
    }

    public static class SpecialMesh
    {
        public const ulong MeshId = 0xE0;
        public const ulong Offset = 0xA0;
        public const ulong Scale = 0xAC;
        public const ulong TextureId = 0x110;
    }

    public static class TaskScheduler
    {
        public const ulong JobEnd = 0xD0;
        public const ulong JobName = 0x18;
        public const ulong JobStart = 0xC8;
        public const ulong Pointer = 0x8F17A58;
    }

    public static class Team
    {
        public const ulong TeamColor = 0xA0;
    }

    public static class Terrain
    {
        public const ulong GrassLength = 0x1D8;
        public const ulong MaterialColors = 0x4A8;
        public const ulong WaterColor = 0x1C8;
        public const ulong WaterReflectance = 0x1E0;
        public const ulong WaterTransparency = 0x1E4;
        public const ulong WaterWaveSize = 0x1E8;
        public const ulong WaterWaveSpeed = 0x1EC;
    }

    public static class TextButton
    {
        public const ulong AutoButtonColor = 0x6AC;
        public const ulong ContentText = 0xA48;
        public const ulong LineHeight = 0xB60;
        public const ulong LocalizedText = 0xA48;
        public const ulong MaxVisibleGraphemes = 0xD7C;
        public const ulong Modal = 0x6AD;
        public const ulong RichText = 0xA45;
        public const ulong Selected = 0x6AE;
        public const ulong Text = 0xA48;
        public const ulong TextColor3 = 0xD60;
        public const ulong TextDirection = 0xC00;
        public const ulong TextScaled = 0xA31;
        public const ulong TextSize = 0xD84;
        public const ulong TextStrokeColor3 = 0xD6C;
        public const ulong TextStrokeTransparency = 0xD88;
        public const ulong TextTransparency = 0xD8C;
        public const ulong TextTruncate = 0xD90;
        public const ulong TextWrapped = 0xC58;
        public const ulong TextXAlignment = 0xD94;
        public const ulong TextYAlignment = 0xBA8;
    }

    public static class TextLabel
    {
        public const ulong ContentText = 0x7C8;
        public const ulong LineHeight = 0x8E0;
        public const ulong LocalizedText = 0x7C8;
        public const ulong MaxVisibleGraphemes = 0xAFC;
        public const ulong RichText = 0x9DE;
        public const ulong Text = 0x7C8;
        public const ulong TextColor3 = 0xAE0;
        public const ulong TextDirection = 0x980;
        public const ulong TextScaled = 0x7B1;
        public const ulong TextSize = 0xB04;
        public const ulong TextStrokeColor3 = 0xAEC;
        public const ulong TextStrokeTransparency = 0xB08;
        public const ulong TextTransparency = 0xB0C;
        public const ulong TextTruncate = 0xB10;
        public const ulong TextWrapped = 0x9D8;
        public const ulong TextXAlignment = 0xB14;
        public const ulong TextYAlignment = 0x928;
    }

    public static class Tool
    {
        public const ulong CanBeDropped = 0x4A8;
        public const ulong Enabled = 0x4A9;
        public const ulong Grip = 0x478;
        public const ulong GripForward = 0x490;
        public const ulong GripPos = 0x49C;
        public const ulong GripRight = 0x478;
        public const ulong GripUp = 0x484;
        public const ulong ManualActivationOnly = 0x4AA;
        public const ulong RequiresHandle = 0x4AB;
        public const ulong Tooltip = 0x458;
    }

    public static class Types
    {
        public const ulong AllTypes = 0x8EFBF28;
    }

    public static class Value
    {
        public const ulong Value = 0xA0;
    }

    public static class VehicleSeat
    {
        public const ulong MaxSpeed = 0x210;
        public const ulong Occupant = 0x1F0;
        public const ulong SteerFloat = 0x214;
        public const ulong ThrottleFloat = 0x218;
        public const ulong Torque = 0x21C;
        public const ulong TurnSpeed = 0x220;
    }

    public static class VisualEngine
    {
        public const ulong Dimensions = 0xB10;
        public const ulong FakeDataModel = 0xAF0;
        public const ulong Pointer = 0x8A07518;
        public const ulong RenderView = 0xC50;
        public const ulong ViewMatrix = 0x1B0;
    }

    public static class Workspace
    {
        public const ulong CurrentCamera = 0x4A8;
        public const ulong ReadOnlyGravity = 0x9F8;
        public const ulong World = 0x408;
    }

    public static class World
    {
        public const ulong AirProperties = 0x228;
        public const ulong Gravity = 0x210;
        public const ulong Primitives = 0x298;
        public const ulong WorldSteps = 0x870;
    }

    public enum ReflectionType
    {
        Null = 0x0,
        Bool = 0x1,
        Int = 0x2,
        Int64 = 0x3,
        Float = 0x4,
        Double = 0x5,
        String = 0x6,
        ProtectedString = 0x7,
        Instance = 0x8,
        Instances = 0x9,
        Ray = 0xA,
        Vector2 = 0xB,
        Vector3 = 0xC,
        Vector2int16 = 0xD,
        Vector3int16 = 0xE,
        Rect2D = 0xF,
        CoordinateFrame = 0x10,
        Color3 = 0x11,
        Color3uint8 = 0x12,
        UDim = 0x13,
        UDim2 = 0x14,
        Faces = 0x15,
        Axes = 0x16,
        Region3 = 0x17,
        Region3int16 = 0x18,
        CellId = 0x19,
        GuidData = 0x1A,
        PhysicalProperties = 0x1B,
        BrickColor = 0x1C,
        SystemAddress = 0x1D,
        BinaryString = 0x1E,
        Surface = 0x1F,
        CollectionHandle = 0x20,
        Enum = 0x21,
        Property = 0x22,
        Tuple = 0x23,
        Array = 0x24,
        Dictionary = 0x25,
        Map = 0x26,
        Variant = 0x27,
        GenericFunction = 0x28,
        Function = 0x29,
        ColorSequence = 0x2A,
        ColorSequenceKeypoint = 0x2B,
        NumberRange = 0x2C,
        NumberSequence = 0x2D,
        NumberSequenceKeypoint = 0x2E,
        Connection = 0x30,
        ContentId = 0x31,
        DescribedBase = 0x32,
        RefType = 0x33,
        EventInstance = 0x36,
        TweenInfo = 0x37,
        DockWidgetPluginGuiInfo = 0x38,
        PluginDrag = 0x39,
        Random = 0x3A,
        PathWaypoint = 0x3B,
        FloatCurveKey = 0x3C,
        RotationCurveKey = 0x3D,
        ValueCurveKey = 0x3E,
        SharedString = 0x3F,
        DateTime = 0x40,
        RaycastParams = 0x41,
        RaycastResult = 0x42,
        OverlapParams = 0x43,
        LazyTable = 0x44,
        DebugTable = 0x45,
        CatalogSearchParams = 0x46,
        OptionalCoordinateFrame = 0x47,
        CSGPropertyData = 0x48,
        UniqueId = 0x49,
        Font = 0x4A,
        SharedTable = 0x4B,
        SharedTableIterator = 0x4C,
        AnimationMask = 0x4D,
        AnimationPose = 0x4E,
        ClipEvaluator = 0x4F,
        OpenCloudModel = 0x50,
        InstanceRef = 0x51,
        SecurityCapabilities = 0x52,
        ArticulatedJoint = 0x53,
        AnimationContext = 0x54,
        Secret = 0x55,
        Buffer = 0x56,
        Path2DControlPoint = 0x57,
        ReplicationPV = 0x58,
        FacsReplicationData = 0x59,
        AnimationMaskModifier = 0x5A,
        Content = 0x5B,
        NetAssetHandle = 0x5C,
        NetAssetRef = 0x5D,
        Object = 0x5E,
        AdReward = 0x5F,
        AssetContentMap = 0x60,
        SlimReplicationData = 0x61,
        User = 0x62,
        WebViewParams = 0x63,
        AnimTrackPlayState = 0x64,
        AnimTrackMetadata = 0x65,
        AnimTrackWeight = 0x66,
        ScopedInstanceIdentity = 0x67,
    }

} // namespace RobloxOffsets
