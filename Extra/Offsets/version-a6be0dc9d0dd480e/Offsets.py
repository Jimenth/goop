# Github: https://git.jonah.cool/jonah/roblox-dumper
# Roblox Version: version-a6be0dc9d0dd480e
# Time Taken: 5875 ms (5.875000 seconds)
# Total Offsets: 315

class Offsets:
    ROBLOX_VERSION = "version-a6be0dc9d0dd480e"

    class AirProperties:
        AirDensity = 24
        GlobalWind = 60

    class Atmosphere:
        Color = 160
        Decay = 172
        Density = 184
        Glare = 188
        Haze = 192
        Offset = 196

    class BasePart:
        CastShadow = 288
        Color3 = 284
        Locked = 289
        Massless = 290
        Primitive = 376
        Reflectance = 244
        Shape = 448
        Transparency = 280

    class BloomEffect:
        Intensity = 160
        Size = 164
        Threshold = 168

    class CachedItem:
        FileMeshData = 64

    class Camera:
        CFrame = 192
        CameraSubject = 176
        FieldOfView = 296
        Position = 228
        Rotation = 192
        ViewportInt16 = 644
        ViewportSize = 708

    class CharacterMesh:
        BaseTextureId = 176
        BodyPart = 304
        MeshId = 224
        OverlayTextureId = 272

    class ClassDescriptor:
        ClassName = 8
        Creator = 576
        EventDescriptors = 136
        FunctionDescriptors = 208
        PropertyDescriptors = 64

    class Creator:
        MapEnd = 142140512
        MapStart = 142140504

    class DataModel:
        CreatorId = 400
        GameId = 408
        GameLoaded = 1464
        JobId = 264
        PlaceId = 416
        ServerIP = 1440
        Workspace = 360

    class Descriptor:
        Name = 8

    class FakeDataModel:
        Pointer = 150501000
        RealDataModel = 504

    class FileMeshData:
        AabbMax = 396
        AabbMin = 384
        Faces = 48
        FacesEnd = 56
        Vertices = 0
        VerticesEnd = 8

    class Fire:
        FireProximityPrompt = 56465664

    class FunctionDescriptor:
        Function = 128

    class Functions:
        FindPartOnRay = 18446604833579249680
        FindPartOnRayWithIgnoreList = 18446604833579250128
        FindPartOnRayWithWhitelist = 18446604833581113840
        FireServer = 18446604833580787600
        Print = 29983296
        Raycast = 18446604833581116528
        SetParent = 13556960
        SetParentInternal = 30292944
        Shapecast = 18446604833580547616

    class GuiBase2D:
        AbsolutePosition = 240
        AbsoluteRotation = 208
        AbsoluteSize = 252

    class GuiObject:
        Active = 832
        AnchorPoint = 752
        AutomaticSize = 760
        BackgroundColor3 = 728
        BackgroundTransparency = 764
        BorderColor3 = 740
        BorderMode = 768
        BorderSizePixel = 772
        ClipsDescendants = 833
        GuiState = 784
        Interactable = 835
        LayoutOrder = 788
        Position = 680
        Rotation = 208
        Selectable = 836
        SelectionOrder = 816
        Size = 712
        SizeConstraint = 824
        Visible = 837
        ZIndex = 828

    class Highlight:
        Adornee = 160
        DepthMode = 200
        Enabled = 220
        FillColor = 176
        FillTransparency = 204
        OutlineColor = 188
        OutlineTransparency = 212

    class HopperBin:
        BinType = 1112

    class Humanoid:
        AutoJumpEnabled = 460
        AutoRotate = 461
        AutomaticScalingEnabled = 462
        BreakJointsOnDeath = 464
        CameraOffset = 272
        DisplayDistanceType = 372
        EvaluateStateMachine = 465
        Health = 388
        HealthDisplayDistance = 380
        HealthDisplayType = 384
        HipHeight = 392
        JumpHeight = 408
        JumpPower = 412
        MaxHealth = 416
        MaxSlopeAngle = 420
        NameDisplayDistance = 424
        NameOcclusion = 428
        RequiresNeck = 470
        RigType = 440
        SeatPart = 240
        Sit = 471
        TargetPoint = 320
        UseJumpPower = 473
        WalkSpeed = 456
        WalkSpeedCheck = 924
        WalkToPoint = 344

    class ICreator:
        Create = 0

    class Instance:
        ChildrenEnd = 8
        ChildrenStart = 112
        ClassDescriptor = 24
        Name = 0
        NameContainer = 104
        Parent = 96

    class Lighting:
        Ambient = 184
        Atmosphere = 456
        Brightness = 256
        ClockTime = 176
        ColorShift_Bottom = 196
        ColorShift_Top = 208
        EnvironmentDiffuseScale = 260
        EnvironmentSpecularScale = 264
        ExposureCompensation = 268
        FogColor = 220
        FogEnd = 276
        FogStart = 280
        OutdoorAmbient = 232
        ShadowSoftness = 296
        Sky = 440

    class LightingParameters:  # these are in the lighting service
        GeographicLatitude = 284
        LightColor = 332
        LightDirection = 344
        SkyAmbient = 320
        SkyAmbient2 = 288
        Source = 356
        TrueMoonPosition = 372
        TrueSunPosition = 360

    class LruHolder:
        MemEnforcedLRUCache = 32

    class LruNode:
        CachedItem = 64
        MeshId = 16
        Next = 0

    class MaterialColors:
        Asphalt = 48
        Basalt = 39
        Brick = 15
        Cobblestone = 51
        Concrete = 12
        CrackedLava = 45
        Glacier = 27
        Grass = 6
        Ground = 42
        Ice = 54
        LeafyGrass = 57
        Limestone = 63
        Mud = 36
        Pavement = 66
        Rock = 24
        Salt = 60
        Sand = 18
        Sandstone = 33
        Slate = 9
        Snow = 30
        WoodPlanks = 21

    class MemEnforcedLRUCache:
        Head = 8

    class MeshContentProvider:
        LruHolder = 192

    class MeshPart:
        MeshId = 784
        TextureId = 832

    class Model:
        PrimaryPart = 584
        Scale = 308

    class Player:
        AccountAge = 900
        Character = 704
        DisplayName = 288
        HealthDisplayDistance = 960
        LocaleId = 1888
        NameDisplayDistance = 976
        Team = 768
        TeamColor = 984
        UserId = 184

    class Players:
        LocalPlayer = 280

    class Primitive:
        AssemblyAngularVelocity = 236
        AssemblyLinearVelocity = 224
        CFrame = 52
        Material = 598
        Orientation = 52
        Part = 544
        Position = 88
        PrimitiveFlags = 446
        Rotation = 52
        Size = 88

    class PrimitiveFlags:
        Anchored = 2
        CanCollide = 8
        CanQuery = 32
        CanTouch = 16

    class PropertyDescriptor:
        GetSetImpl = 184
        TType = 112

    class ProximityPrompt:
        ActionText = 152
        Enabled = 286
        HoldDuration = 264
        KeyboardKeyCode = 268
        MaxActivationDistance = 272
        ObjectText = 184
        RequiresLineOfSight = 287

    class RenderView:
        DeviceD3D11 = 16
        LightingValid = 632
        SkyboxValid = 653

    class Seat:
        Occupant = 512

    class Sky:
        MoonAngularSize = 556
        MoonTextureId = 176
        SkyboxBk = 224
        SkyboxDn = 272
        SkyboxFt = 320
        SkyboxLf = 368
        SkyboxOrientation = 544
        SkyboxRt = 416
        SkyboxUp = 464
        StarCount = 560
        SunAngularSize = 564
        SunTextureId = 512

    class SpecialMesh:
        MeshId = 224
        Offset = 160
        Scale = 172
        TextureId = 272

    class TaskScheduler:
        JobEnd = 208
        JobName = 24
        JobStart = 200
        Pointer = 150043224

    class Team:
        TeamColor = 160

    class Terrain:
        GrassLength = 472
        MaterialColors = 1192
        WaterColor = 456
        WaterReflectance = 480
        WaterTransparency = 484
        WaterWaveSize = 488
        WaterWaveSpeed = 492

    class TextButton:
        AutoButtonColor = 1708
        ContentText = 2632
        LineHeight = 2912
        LocalizedText = 2632
        MaxVisibleGraphemes = 3452
        Modal = 1709
        RichText = 2629
        Selected = 1710
        Text = 2632
        TextColor3 = 3424
        TextDirection = 3072
        TextScaled = 2609
        TextSize = 3460
        TextStrokeColor3 = 3436
        TextStrokeTransparency = 3464
        TextTransparency = 3468
        TextTruncate = 3472
        TextWrapped = 3160
        TextXAlignment = 3476
        TextYAlignment = 2984

    class TextLabel:
        ContentText = 1992
        LineHeight = 2272
        LocalizedText = 1992
        MaxVisibleGraphemes = 2812
        RichText = 2526
        Text = 1992
        TextColor3 = 2784
        TextDirection = 2432
        TextScaled = 1969
        TextSize = 2820
        TextStrokeColor3 = 2796
        TextStrokeTransparency = 2824
        TextTransparency = 2828
        TextTruncate = 2832
        TextWrapped = 2520
        TextXAlignment = 2836
        TextYAlignment = 2344

    class Tool:
        CanBeDropped = 1192
        Enabled = 1193
        Grip = 1144
        GripForward = 1168
        GripPos = 1180
        GripRight = 1144
        GripUp = 1156
        ManualActivationOnly = 1194
        RequiresHandle = 1195
        Tooltip = 1112

    class Types:
        AllTypes = 149929768

    class Value:
        Value = 160

    class VehicleSeat:
        MaxSpeed = 528
        Occupant = 496
        SteerFloat = 532
        ThrottleFloat = 536
        Torque = 540
        TurnSpeed = 544

    class VisualEngine:
        Dimensions = 2832
        FakeDataModel = 2800
        Pointer = 144733464
        RenderView = 3152
        ViewMatrix = 432

    class Workspace:
        CurrentCamera = 1192
        ReadOnlyGravity = 2552
        World = 1032

    class World:
        AirProperties = 552
        Gravity = 528
        Primitives = 664
        WorldSteps = 2160


    class ReflectionType:
        Null = 0
        Bool = 1
        Int = 2
        Int64 = 3
        Float = 4
        Double = 5
        String = 6
        ProtectedString = 7
        Instance = 8
        Instances = 9
        Ray = 10
        Vector2 = 11
        Vector3 = 12
        Vector2int16 = 13
        Vector3int16 = 14
        Rect2D = 15
        CoordinateFrame = 16
        Color3 = 17
        Color3uint8 = 18
        UDim = 19
        UDim2 = 20
        Faces = 21
        Axes = 22
        Region3 = 23
        Region3int16 = 24
        CellId = 25
        GuidData = 26
        PhysicalProperties = 27
        BrickColor = 28
        SystemAddress = 29
        BinaryString = 30
        Surface = 31
        CollectionHandle = 32
        Enum = 33
        Property = 34
        Tuple = 35
        Array = 36
        Dictionary = 37
        Map = 38
        Variant = 39
        GenericFunction = 40
        Function = 41
        ColorSequence = 42
        ColorSequenceKeypoint = 43
        NumberRange = 44
        NumberSequence = 45
        NumberSequenceKeypoint = 46
        Connection = 48
        ContentId = 49
        DescribedBase = 50
        RefType = 51
        EventInstance = 54
        TweenInfo = 55
        DockWidgetPluginGuiInfo = 56
        PluginDrag = 57
        Random = 58
        PathWaypoint = 59
        FloatCurveKey = 60
        RotationCurveKey = 61
        ValueCurveKey = 62
        SharedString = 63
        DateTime = 64
        RaycastParams = 65
        RaycastResult = 66
        OverlapParams = 67
        LazyTable = 68
        DebugTable = 69
        CatalogSearchParams = 70
        OptionalCoordinateFrame = 71
        CSGPropertyData = 72
        UniqueId = 73
        Font = 74
        SharedTable = 75
        SharedTableIterator = 76
        AnimationMask = 77
        AnimationPose = 78
        ClipEvaluator = 79
        OpenCloudModel = 80
        InstanceRef = 81
        SecurityCapabilities = 82
        ArticulatedJoint = 83
        AnimationContext = 84
        Secret = 85
        Buffer = 86
        Path2DControlPoint = 87
        ReplicationPV = 88
        FacsReplicationData = 89
        AnimationMaskModifier = 90
        Content = 91
        NetAssetHandle = 92
        NetAssetRef = 93
        Object = 94
        AdReward = 95
        AssetContentMap = 96
        SlimReplicationData = 97
        User = 98
        WebViewParams = 99
        AnimTrackPlayState = 100
        AnimTrackMetadata = 101
        AnimTrackWeight = 102
        ScopedInstanceIdentity = 103

