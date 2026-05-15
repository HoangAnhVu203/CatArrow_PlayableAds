var Deserializers = {}
Deserializers["UnityEngine.JointSpring"] = function (request, data, root) {
  var i2550 = root || request.c( 'UnityEngine.JointSpring' )
  var i2551 = data
  i2550.spring = i2551[0]
  i2550.damper = i2551[1]
  i2550.targetPosition = i2551[2]
  return i2550
}

Deserializers["UnityEngine.JointMotor"] = function (request, data, root) {
  var i2552 = root || request.c( 'UnityEngine.JointMotor' )
  var i2553 = data
  i2552.m_TargetVelocity = i2553[0]
  i2552.m_Force = i2553[1]
  i2552.m_FreeSpin = i2553[2]
  return i2552
}

Deserializers["UnityEngine.JointLimits"] = function (request, data, root) {
  var i2554 = root || request.c( 'UnityEngine.JointLimits' )
  var i2555 = data
  i2554.m_Min = i2555[0]
  i2554.m_Max = i2555[1]
  i2554.m_Bounciness = i2555[2]
  i2554.m_BounceMinVelocity = i2555[3]
  i2554.m_ContactDistance = i2555[4]
  i2554.minBounce = i2555[5]
  i2554.maxBounce = i2555[6]
  return i2554
}

Deserializers["UnityEngine.JointDrive"] = function (request, data, root) {
  var i2556 = root || request.c( 'UnityEngine.JointDrive' )
  var i2557 = data
  i2556.m_PositionSpring = i2557[0]
  i2556.m_PositionDamper = i2557[1]
  i2556.m_MaximumForce = i2557[2]
  i2556.m_UseAcceleration = i2557[3]
  return i2556
}

Deserializers["UnityEngine.SoftJointLimitSpring"] = function (request, data, root) {
  var i2558 = root || request.c( 'UnityEngine.SoftJointLimitSpring' )
  var i2559 = data
  i2558.m_Spring = i2559[0]
  i2558.m_Damper = i2559[1]
  return i2558
}

Deserializers["UnityEngine.SoftJointLimit"] = function (request, data, root) {
  var i2560 = root || request.c( 'UnityEngine.SoftJointLimit' )
  var i2561 = data
  i2560.m_Limit = i2561[0]
  i2560.m_Bounciness = i2561[1]
  i2560.m_ContactDistance = i2561[2]
  return i2560
}

Deserializers["UnityEngine.WheelFrictionCurve"] = function (request, data, root) {
  var i2562 = root || request.c( 'UnityEngine.WheelFrictionCurve' )
  var i2563 = data
  i2562.m_ExtremumSlip = i2563[0]
  i2562.m_ExtremumValue = i2563[1]
  i2562.m_AsymptoteSlip = i2563[2]
  i2562.m_AsymptoteValue = i2563[3]
  i2562.m_Stiffness = i2563[4]
  return i2562
}

Deserializers["UnityEngine.JointAngleLimits2D"] = function (request, data, root) {
  var i2564 = root || request.c( 'UnityEngine.JointAngleLimits2D' )
  var i2565 = data
  i2564.m_LowerAngle = i2565[0]
  i2564.m_UpperAngle = i2565[1]
  return i2564
}

Deserializers["UnityEngine.JointMotor2D"] = function (request, data, root) {
  var i2566 = root || request.c( 'UnityEngine.JointMotor2D' )
  var i2567 = data
  i2566.m_MotorSpeed = i2567[0]
  i2566.m_MaximumMotorTorque = i2567[1]
  return i2566
}

Deserializers["UnityEngine.JointSuspension2D"] = function (request, data, root) {
  var i2568 = root || request.c( 'UnityEngine.JointSuspension2D' )
  var i2569 = data
  i2568.m_DampingRatio = i2569[0]
  i2568.m_Frequency = i2569[1]
  i2568.m_Angle = i2569[2]
  return i2568
}

Deserializers["UnityEngine.JointTranslationLimits2D"] = function (request, data, root) {
  var i2570 = root || request.c( 'UnityEngine.JointTranslationLimits2D' )
  var i2571 = data
  i2570.m_LowerTranslation = i2571[0]
  i2570.m_UpperTranslation = i2571[1]
  return i2570
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Texture2D"] = function (request, data, root) {
  var i2572 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Texture2D' )
  var i2573 = data
  i2572.name = i2573[0]
  i2572.width = i2573[1]
  i2572.height = i2573[2]
  i2572.mipmapCount = i2573[3]
  i2572.anisoLevel = i2573[4]
  i2572.filterMode = i2573[5]
  i2572.hdr = !!i2573[6]
  i2572.format = i2573[7]
  i2572.wrapMode = i2573[8]
  i2572.alphaIsTransparency = !!i2573[9]
  i2572.alphaSource = i2573[10]
  i2572.graphicsFormat = i2573[11]
  i2572.sRGBTexture = !!i2573[12]
  i2572.desiredColorSpace = i2573[13]
  i2572.wrapU = i2573[14]
  i2572.wrapV = i2573[15]
  return i2572
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material"] = function (request, data, root) {
  var i2574 = root || new pc.UnityMaterial()
  var i2575 = data
  i2574.name = i2575[0]
  request.r(i2575[1], i2575[2], 0, i2574, 'shader')
  i2574.renderQueue = i2575[3]
  i2574.enableInstancing = !!i2575[4]
  var i2577 = i2575[5]
  var i2576 = []
  for(var i = 0; i < i2577.length; i += 1) {
    i2576.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter', i2577[i + 0]) );
  }
  i2574.floatParameters = i2576
  var i2579 = i2575[6]
  var i2578 = []
  for(var i = 0; i < i2579.length; i += 1) {
    i2578.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter', i2579[i + 0]) );
  }
  i2574.colorParameters = i2578
  var i2581 = i2575[7]
  var i2580 = []
  for(var i = 0; i < i2581.length; i += 1) {
    i2580.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter', i2581[i + 0]) );
  }
  i2574.vectorParameters = i2580
  var i2583 = i2575[8]
  var i2582 = []
  for(var i = 0; i < i2583.length; i += 1) {
    i2582.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter', i2583[i + 0]) );
  }
  i2574.textureParameters = i2582
  var i2585 = i2575[9]
  var i2584 = []
  for(var i = 0; i < i2585.length; i += 1) {
    i2584.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag', i2585[i + 0]) );
  }
  i2574.materialFlags = i2584
  return i2574
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter"] = function (request, data, root) {
  var i2588 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter' )
  var i2589 = data
  i2588.name = i2589[0]
  i2588.value = i2589[1]
  return i2588
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter"] = function (request, data, root) {
  var i2592 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter' )
  var i2593 = data
  i2592.name = i2593[0]
  i2592.value = new pc.Color(i2593[1], i2593[2], i2593[3], i2593[4])
  return i2592
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter"] = function (request, data, root) {
  var i2596 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter' )
  var i2597 = data
  i2596.name = i2597[0]
  i2596.value = new pc.Vec4( i2597[1], i2597[2], i2597[3], i2597[4] )
  return i2596
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter"] = function (request, data, root) {
  var i2600 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter' )
  var i2601 = data
  i2600.name = i2601[0]
  request.r(i2601[1], i2601[2], 0, i2600, 'value')
  return i2600
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag"] = function (request, data, root) {
  var i2604 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag' )
  var i2605 = data
  i2604.name = i2605[0]
  i2604.enabled = !!i2605[1]
  return i2604
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.RectTransform"] = function (request, data, root) {
  var i2606 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.RectTransform' )
  var i2607 = data
  i2606.pivot = new pc.Vec2( i2607[0], i2607[1] )
  i2606.anchorMin = new pc.Vec2( i2607[2], i2607[3] )
  i2606.anchorMax = new pc.Vec2( i2607[4], i2607[5] )
  i2606.sizeDelta = new pc.Vec2( i2607[6], i2607[7] )
  i2606.anchoredPosition3D = new pc.Vec3( i2607[8], i2607[9], i2607[10] )
  i2606.rotation = new pc.Quat(i2607[11], i2607[12], i2607[13], i2607[14])
  i2606.scale = new pc.Vec3( i2607[15], i2607[16], i2607[17] )
  return i2606
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer"] = function (request, data, root) {
  var i2608 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer' )
  var i2609 = data
  i2608.cullTransparentMesh = !!i2609[0]
  return i2608
}

Deserializers["UnityEngine.UI.Image"] = function (request, data, root) {
  var i2610 = root || request.c( 'UnityEngine.UI.Image' )
  var i2611 = data
  request.r(i2611[0], i2611[1], 0, i2610, 'm_Sprite')
  i2610.m_Type = i2611[2]
  i2610.m_PreserveAspect = !!i2611[3]
  i2610.m_FillCenter = !!i2611[4]
  i2610.m_FillMethod = i2611[5]
  i2610.m_FillAmount = i2611[6]
  i2610.m_FillClockwise = !!i2611[7]
  i2610.m_FillOrigin = i2611[8]
  i2610.m_UseSpriteMesh = !!i2611[9]
  i2610.m_PixelsPerUnitMultiplier = i2611[10]
  request.r(i2611[11], i2611[12], 0, i2610, 'm_Material')
  i2610.m_Maskable = !!i2611[13]
  i2610.m_Color = new pc.Color(i2611[14], i2611[15], i2611[16], i2611[17])
  i2610.m_RaycastTarget = !!i2611[18]
  i2610.m_RaycastPadding = new pc.Vec4( i2611[19], i2611[20], i2611[21], i2611[22] )
  return i2610
}

Deserializers["PanelLock"] = function (request, data, root) {
  var i2612 = root || request.c( 'PanelLock' )
  var i2613 = data
  i2612.isDestroyOnClose = !!i2613[0]
  return i2612
}

Deserializers["UIPanelSlider"] = function (request, data, root) {
  var i2614 = root || request.c( 'UIPanelSlider' )
  var i2615 = data
  request.r(i2615[0], i2615[1], 0, i2614, 'rect')
  i2614.duration = i2615[2]
  return i2614
}

Deserializers["UnityEngine.UI.Text"] = function (request, data, root) {
  var i2616 = root || request.c( 'UnityEngine.UI.Text' )
  var i2617 = data
  i2616.m_FontData = request.d('UnityEngine.UI.FontData', i2617[0], i2616.m_FontData)
  i2616.m_Text = i2617[1]
  request.r(i2617[2], i2617[3], 0, i2616, 'm_Material')
  i2616.m_Maskable = !!i2617[4]
  i2616.m_Color = new pc.Color(i2617[5], i2617[6], i2617[7], i2617[8])
  i2616.m_RaycastTarget = !!i2617[9]
  i2616.m_RaycastPadding = new pc.Vec4( i2617[10], i2617[11], i2617[12], i2617[13] )
  return i2616
}

Deserializers["UnityEngine.UI.FontData"] = function (request, data, root) {
  var i2618 = root || request.c( 'UnityEngine.UI.FontData' )
  var i2619 = data
  request.r(i2619[0], i2619[1], 0, i2618, 'm_Font')
  i2618.m_FontSize = i2619[2]
  i2618.m_FontStyle = i2619[3]
  i2618.m_BestFit = !!i2619[4]
  i2618.m_MinSize = i2619[5]
  i2618.m_MaxSize = i2619[6]
  i2618.m_Alignment = i2619[7]
  i2618.m_AlignByGeometry = !!i2619[8]
  i2618.m_RichText = !!i2619[9]
  i2618.m_HorizontalOverflow = i2619[10]
  i2618.m_VerticalOverflow = i2619[11]
  i2618.m_LineSpacing = i2619[12]
  return i2618
}

Deserializers["UnityEngine.UI.Outline"] = function (request, data, root) {
  var i2620 = root || request.c( 'UnityEngine.UI.Outline' )
  var i2621 = data
  i2620.m_EffectColor = new pc.Color(i2621[0], i2621[1], i2621[2], i2621[3])
  i2620.m_EffectDistance = new pc.Vec2( i2621[4], i2621[5] )
  i2620.m_UseGraphicAlpha = !!i2621[6]
  return i2620
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.GameObject"] = function (request, data, root) {
  var i2622 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.GameObject' )
  var i2623 = data
  i2622.name = i2623[0]
  i2622.tagId = i2623[1]
  i2622.enabled = !!i2623[2]
  i2622.isStatic = !!i2623[3]
  i2622.layer = i2623[4]
  return i2622
}

Deserializers["PanelHome"] = function (request, data, root) {
  var i2624 = root || request.c( 'PanelHome' )
  var i2625 = data
  request.r(i2625[0], i2625[1], 0, i2624, 'content')
  request.r(i2625[2], i2625[3], 0, i2624, 'itemPrefab')
  request.r(i2625[4], i2625[5], 0, i2624, 'playButton')
  i2624.showNextCount = i2625[6]
  i2624.isDestroyOnClose = !!i2625[7]
  return i2624
}

Deserializers["Spine.Unity.SkeletonGraphic"] = function (request, data, root) {
  var i2626 = root || request.c( 'Spine.Unity.SkeletonGraphic' )
  var i2627 = data
  request.r(i2627[0], i2627[1], 0, i2626, 'skeletonDataAsset')
  i2626.initialSkinName = i2627[2]
  i2626.initialFlipX = !!i2627[3]
  i2626.initialFlipY = !!i2627[4]
  i2626.startingAnimation = i2627[5]
  i2626.startingLoop = !!i2627[6]
  i2626.timeScale = i2627[7]
  i2626.freeze = !!i2627[8]
  i2626.updateWhenInvisible = i2627[9]
  i2626.unscaledTime = !!i2627[10]
  i2626.allowMultipleCanvasRenderers = !!i2627[11]
  var i2629 = i2627[12]
  var i2628 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.CanvasRenderer')))
  for(var i = 0; i < i2629.length; i += 2) {
  request.r(i2629[i + 0], i2629[i + 1], 1, i2628, '')
  }
  i2626.canvasRenderers = i2628
  i2626.enableSeparatorSlots = !!i2627[13]
  i2626.updateSeparatorPartLocation = !!i2627[14]
  var i2631 = i2627[15]
  var i2630 = []
  for(var i = 0; i < i2631.length; i += 1) {
    i2630.push( i2631[i + 0] );
  }
  i2626.separatorSlotNames = i2630
  var i2633 = i2627[16]
  var i2632 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Transform')))
  for(var i = 0; i < i2633.length; i += 2) {
  request.r(i2633[i + 0], i2633[i + 1], 1, i2632, '')
  }
  i2626.separatorParts = i2632
  i2626.meshGenerator = request.d('Spine.Unity.MeshGenerator', i2627[17], i2626.meshGenerator)
  request.r(i2627[18], i2627[19], 0, i2626, 'm_Material')
  i2626.m_Maskable = !!i2627[20]
  i2626.m_Color = new pc.Color(i2627[21], i2627[22], i2627[23], i2627[24])
  i2626.m_RaycastTarget = !!i2627[25]
  i2626.m_RaycastPadding = new pc.Vec4( i2627[26], i2627[27], i2627[28], i2627[29] )
  return i2626
}

Deserializers["Spine.Unity.MeshGenerator"] = function (request, data, root) {
  var i2640 = root || request.c( 'Spine.Unity.MeshGenerator' )
  var i2641 = data
  i2640.settings = request.d('Spine.Unity.MeshGenerator+Settings', i2641[0], i2640.settings)
  return i2640
}

Deserializers["Spine.Unity.MeshGenerator+Settings"] = function (request, data, root) {
  var i2642 = root || request.c( 'Spine.Unity.MeshGenerator+Settings' )
  var i2643 = data
  i2642.useClipping = !!i2643[0]
  i2642.zSpacing = i2643[1]
  i2642.pmaVertexColors = !!i2643[2]
  i2642.tintBlack = !!i2643[3]
  i2642.canvasGroupTintBlack = !!i2643[4]
  i2642.calculateTangents = !!i2643[5]
  i2642.addNormals = !!i2643[6]
  i2642.immutableTriangles = !!i2643[7]
  return i2642
}

Deserializers["UnityEngine.UI.Button"] = function (request, data, root) {
  var i2644 = root || request.c( 'UnityEngine.UI.Button' )
  var i2645 = data
  i2644.m_OnClick = request.d('UnityEngine.UI.Button+ButtonClickedEvent', i2645[0], i2644.m_OnClick)
  i2644.m_Navigation = request.d('UnityEngine.UI.Navigation', i2645[1], i2644.m_Navigation)
  i2644.m_Transition = i2645[2]
  i2644.m_Colors = request.d('UnityEngine.UI.ColorBlock', i2645[3], i2644.m_Colors)
  i2644.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i2645[4], i2644.m_SpriteState)
  i2644.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i2645[5], i2644.m_AnimationTriggers)
  i2644.m_Interactable = !!i2645[6]
  request.r(i2645[7], i2645[8], 0, i2644, 'm_TargetGraphic')
  return i2644
}

Deserializers["UnityEngine.UI.Button+ButtonClickedEvent"] = function (request, data, root) {
  var i2646 = root || request.c( 'UnityEngine.UI.Button+ButtonClickedEvent' )
  var i2647 = data
  i2646.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i2647[0], i2646.m_PersistentCalls)
  return i2646
}

Deserializers["UnityEngine.Events.PersistentCallGroup"] = function (request, data, root) {
  var i2648 = root || request.c( 'UnityEngine.Events.PersistentCallGroup' )
  var i2649 = data
  var i2651 = i2649[0]
  var i2650 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Events.PersistentCall')))
  for(var i = 0; i < i2651.length; i += 1) {
    i2650.add(request.d('UnityEngine.Events.PersistentCall', i2651[i + 0]));
  }
  i2648.m_Calls = i2650
  return i2648
}

Deserializers["UnityEngine.Events.PersistentCall"] = function (request, data, root) {
  var i2654 = root || request.c( 'UnityEngine.Events.PersistentCall' )
  var i2655 = data
  request.r(i2655[0], i2655[1], 0, i2654, 'm_Target')
  i2654.m_TargetAssemblyTypeName = i2655[2]
  i2654.m_MethodName = i2655[3]
  i2654.m_Mode = i2655[4]
  i2654.m_Arguments = request.d('UnityEngine.Events.ArgumentCache', i2655[5], i2654.m_Arguments)
  i2654.m_CallState = i2655[6]
  return i2654
}

Deserializers["UnityEngine.Events.ArgumentCache"] = function (request, data, root) {
  var i2656 = root || request.c( 'UnityEngine.Events.ArgumentCache' )
  var i2657 = data
  request.r(i2657[0], i2657[1], 0, i2656, 'm_ObjectArgument')
  i2656.m_ObjectArgumentAssemblyTypeName = i2657[2]
  i2656.m_IntArgument = i2657[3]
  i2656.m_FloatArgument = i2657[4]
  i2656.m_StringArgument = i2657[5]
  i2656.m_BoolArgument = !!i2657[6]
  return i2656
}

Deserializers["UnityEngine.UI.Navigation"] = function (request, data, root) {
  var i2658 = root || request.c( 'UnityEngine.UI.Navigation' )
  var i2659 = data
  i2658.m_Mode = i2659[0]
  i2658.m_WrapAround = !!i2659[1]
  request.r(i2659[2], i2659[3], 0, i2658, 'm_SelectOnUp')
  request.r(i2659[4], i2659[5], 0, i2658, 'm_SelectOnDown')
  request.r(i2659[6], i2659[7], 0, i2658, 'm_SelectOnLeft')
  request.r(i2659[8], i2659[9], 0, i2658, 'm_SelectOnRight')
  return i2658
}

Deserializers["UnityEngine.UI.ColorBlock"] = function (request, data, root) {
  var i2660 = root || request.c( 'UnityEngine.UI.ColorBlock' )
  var i2661 = data
  i2660.m_NormalColor = new pc.Color(i2661[0], i2661[1], i2661[2], i2661[3])
  i2660.m_HighlightedColor = new pc.Color(i2661[4], i2661[5], i2661[6], i2661[7])
  i2660.m_PressedColor = new pc.Color(i2661[8], i2661[9], i2661[10], i2661[11])
  i2660.m_SelectedColor = new pc.Color(i2661[12], i2661[13], i2661[14], i2661[15])
  i2660.m_DisabledColor = new pc.Color(i2661[16], i2661[17], i2661[18], i2661[19])
  i2660.m_ColorMultiplier = i2661[20]
  i2660.m_FadeDuration = i2661[21]
  return i2660
}

Deserializers["UnityEngine.UI.SpriteState"] = function (request, data, root) {
  var i2662 = root || request.c( 'UnityEngine.UI.SpriteState' )
  var i2663 = data
  request.r(i2663[0], i2663[1], 0, i2662, 'm_HighlightedSprite')
  request.r(i2663[2], i2663[3], 0, i2662, 'm_PressedSprite')
  request.r(i2663[4], i2663[5], 0, i2662, 'm_SelectedSprite')
  request.r(i2663[6], i2663[7], 0, i2662, 'm_DisabledSprite')
  return i2662
}

Deserializers["UnityEngine.UI.AnimationTriggers"] = function (request, data, root) {
  var i2664 = root || request.c( 'UnityEngine.UI.AnimationTriggers' )
  var i2665 = data
  i2664.m_NormalTrigger = i2665[0]
  i2664.m_HighlightedTrigger = i2665[1]
  i2664.m_PressedTrigger = i2665[2]
  i2664.m_SelectedTrigger = i2665[3]
  i2664.m_DisabledTrigger = i2665[4]
  return i2664
}

Deserializers["UnityEngine.UI.ScrollRect"] = function (request, data, root) {
  var i2666 = root || request.c( 'UnityEngine.UI.ScrollRect' )
  var i2667 = data
  request.r(i2667[0], i2667[1], 0, i2666, 'm_Content')
  i2666.m_Horizontal = !!i2667[2]
  i2666.m_Vertical = !!i2667[3]
  i2666.m_MovementType = i2667[4]
  i2666.m_Elasticity = i2667[5]
  i2666.m_Inertia = !!i2667[6]
  i2666.m_DecelerationRate = i2667[7]
  i2666.m_ScrollSensitivity = i2667[8]
  request.r(i2667[9], i2667[10], 0, i2666, 'm_Viewport')
  request.r(i2667[11], i2667[12], 0, i2666, 'm_HorizontalScrollbar')
  request.r(i2667[13], i2667[14], 0, i2666, 'm_VerticalScrollbar')
  i2666.m_HorizontalScrollbarVisibility = i2667[15]
  i2666.m_VerticalScrollbarVisibility = i2667[16]
  i2666.m_HorizontalScrollbarSpacing = i2667[17]
  i2666.m_VerticalScrollbarSpacing = i2667[18]
  i2666.m_OnValueChanged = request.d('UnityEngine.UI.ScrollRect+ScrollRectEvent', i2667[19], i2666.m_OnValueChanged)
  return i2666
}

Deserializers["UnityEngine.UI.ScrollRect+ScrollRectEvent"] = function (request, data, root) {
  var i2668 = root || request.c( 'UnityEngine.UI.ScrollRect+ScrollRectEvent' )
  var i2669 = data
  i2668.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i2669[0], i2668.m_PersistentCalls)
  return i2668
}

Deserializers["UnityEngine.UI.Mask"] = function (request, data, root) {
  var i2670 = root || request.c( 'UnityEngine.UI.Mask' )
  var i2671 = data
  i2670.m_ShowMaskGraphic = !!i2671[0]
  return i2670
}

Deserializers["UnityEngine.UI.VerticalLayoutGroup"] = function (request, data, root) {
  var i2672 = root || request.c( 'UnityEngine.UI.VerticalLayoutGroup' )
  var i2673 = data
  i2672.m_Spacing = i2673[0]
  i2672.m_ChildForceExpandWidth = !!i2673[1]
  i2672.m_ChildForceExpandHeight = !!i2673[2]
  i2672.m_ChildControlWidth = !!i2673[3]
  i2672.m_ChildControlHeight = !!i2673[4]
  i2672.m_ChildScaleWidth = !!i2673[5]
  i2672.m_ChildScaleHeight = !!i2673[6]
  i2672.m_ReverseArrangement = !!i2673[7]
  i2672.m_Padding = UnityEngine.RectOffset.FromPaddings(i2673[8], i2673[9], i2673[10], i2673[11])
  i2672.m_ChildAlignment = i2673[12]
  return i2672
}

Deserializers["UnityEngine.UI.ContentSizeFitter"] = function (request, data, root) {
  var i2674 = root || request.c( 'UnityEngine.UI.ContentSizeFitter' )
  var i2675 = data
  i2674.m_HorizontalFit = i2675[0]
  i2674.m_VerticalFit = i2675[1]
  return i2674
}

Deserializers["HomeLevelItemUI"] = function (request, data, root) {
  var i2676 = root || request.c( 'HomeLevelItemUI' )
  var i2677 = data
  request.r(i2677[0], i2677[1], 0, i2676, 'bubble')
  request.r(i2677[2], i2677[3], 0, i2676, 'levelText')
  request.r(i2677[4], i2677[5], 0, i2676, 'normalSprite')
  request.r(i2677[6], i2677[7], 0, i2676, 'currentSprite')
  i2676.normalColor = new pc.Color(i2677[8], i2677[9], i2677[10], i2677[11])
  i2676.currentColor = new pc.Color(i2677[12], i2677[13], i2677[14], i2677[15])
  return i2676
}

Deserializers["PanelCalendar"] = function (request, data, root) {
  var i2678 = root || request.c( 'PanelCalendar' )
  var i2679 = data
  var i2681 = i2679[0]
  var i2680 = []
  for(var i = 0; i < i2681.length; i += 2) {
  request.r(i2681[i + 0], i2681[i + 1], 2, i2680, '')
  }
  i2678.weeks = i2680
  request.r(i2679[1], i2679[2], 0, i2678, 'MonthAndYear')
  i2678.currDate = request.d('System.DateTime', i2679[3], i2678.currDate)
  i2678.futureAlpha = i2679[4]
  request.r(i2679[5], i2679[6], 0, i2678, 'prevMonthBtn')
  request.r(i2679[7], i2679[8], 0, i2678, 'nextMonthBtn')
  request.r(i2679[9], i2679[10], 0, i2678, 'playBtn')
  request.r(i2679[11], i2679[12], 0, i2678, 'monthPercentText')
  request.r(i2679[13], i2679[14], 0, i2678, 'monthFillImage')
  request.r(i2679[15], i2679[16], 0, i2678, 'monthlyArt')
  request.r(i2679[17], i2679[18], 0, i2678, 'monthBaseImage')
  request.r(i2679[19], i2679[20], 0, i2678, 'monthArtImage')
  request.r(i2679[21], i2679[22], 0, i2678, 'lockObjectAtLevel20')
  i2678.lockAtLevel = i2679[23]
  i2678.isDestroyOnClose = !!i2679[24]
  return i2678
}

Deserializers["System.DateTime"] = function (request, data, root) {
  var i2684 = root || request.c( 'System.DateTime' )
  var i2685 = data
  return i2684
}

Deserializers["UnityEngine.UI.HorizontalLayoutGroup"] = function (request, data, root) {
  var i2686 = root || request.c( 'UnityEngine.UI.HorizontalLayoutGroup' )
  var i2687 = data
  i2686.m_Spacing = i2687[0]
  i2686.m_ChildForceExpandWidth = !!i2687[1]
  i2686.m_ChildForceExpandHeight = !!i2687[2]
  i2686.m_ChildControlWidth = !!i2687[3]
  i2686.m_ChildControlHeight = !!i2687[4]
  i2686.m_ChildScaleWidth = !!i2687[5]
  i2686.m_ChildScaleHeight = !!i2687[6]
  i2686.m_ReverseArrangement = !!i2687[7]
  i2686.m_Padding = UnityEngine.RectOffset.FromPaddings(i2687[8], i2687[9], i2687[10], i2687[11])
  i2686.m_ChildAlignment = i2687[12]
  return i2686
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Transform"] = function (request, data, root) {
  var i2688 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Transform' )
  var i2689 = data
  i2688.position = new pc.Vec3( i2689[0], i2689[1], i2689[2] )
  i2688.scale = new pc.Vec3( i2689[3], i2689[4], i2689[5] )
  i2688.rotation = new pc.Quat(i2689[6], i2689[7], i2689[8], i2689[9])
  return i2688
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshFilter"] = function (request, data, root) {
  var i2690 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshFilter' )
  var i2691 = data
  request.r(i2691[0], i2691[1], 0, i2690, 'sharedMesh')
  return i2690
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshRenderer"] = function (request, data, root) {
  var i2692 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshRenderer' )
  var i2693 = data
  request.r(i2693[0], i2693[1], 0, i2692, 'additionalVertexStreams')
  i2692.enabled = !!i2693[2]
  request.r(i2693[3], i2693[4], 0, i2692, 'sharedMaterial')
  var i2695 = i2693[5]
  var i2694 = []
  for(var i = 0; i < i2695.length; i += 2) {
  request.r(i2695[i + 0], i2695[i + 1], 2, i2694, '')
  }
  i2692.sharedMaterials = i2694
  i2692.receiveShadows = !!i2693[6]
  i2692.shadowCastingMode = i2693[7]
  i2692.sortingLayerID = i2693[8]
  i2692.sortingOrder = i2693[9]
  i2692.lightmapIndex = i2693[10]
  i2692.lightmapSceneIndex = i2693[11]
  i2692.lightmapScaleOffset = new pc.Vec4( i2693[12], i2693[13], i2693[14], i2693[15] )
  i2692.lightProbeUsage = i2693[16]
  i2692.reflectionProbeUsage = i2693[17]
  return i2692
}

Deserializers["Spine.Unity.SkeletonAnimation"] = function (request, data, root) {
  var i2698 = root || request.c( 'Spine.Unity.SkeletonAnimation' )
  var i2699 = data
  i2698.loop = !!i2699[0]
  i2698.timeScale = i2699[1]
  request.r(i2699[2], i2699[3], 0, i2698, 'skeletonDataAsset')
  i2698.initialSkinName = i2699[4]
  i2698.initialFlipX = !!i2699[5]
  i2698.initialFlipY = !!i2699[6]
  i2698.updateWhenInvisible = i2699[7]
  i2698.zSpacing = i2699[8]
  i2698.useClipping = !!i2699[9]
  i2698.immutableTriangles = !!i2699[10]
  i2698.pmaVertexColors = !!i2699[11]
  i2698.clearStateOnDisable = !!i2699[12]
  i2698.tintBlack = !!i2699[13]
  i2698.singleSubmesh = !!i2699[14]
  i2698.fixDrawOrder = !!i2699[15]
  i2698.addNormals = !!i2699[16]
  i2698.calculateTangents = !!i2699[17]
  i2698.maskInteraction = i2699[18]
  i2698.maskMaterials = request.d('Spine.Unity.SkeletonRenderer+SpriteMaskInteractionMaterials', i2699[19], i2698.maskMaterials)
  i2698.disableRenderingOnOverride = !!i2699[20]
  i2698._animationName = i2699[21]
  var i2701 = i2699[22]
  var i2700 = []
  for(var i = 0; i < i2701.length; i += 1) {
    i2700.push( i2701[i + 0] );
  }
  i2698.separatorSlotNames = i2700
  return i2698
}

Deserializers["Spine.Unity.SkeletonRenderer+SpriteMaskInteractionMaterials"] = function (request, data, root) {
  var i2702 = root || request.c( 'Spine.Unity.SkeletonRenderer+SpriteMaskInteractionMaterials' )
  var i2703 = data
  var i2705 = i2703[0]
  var i2704 = []
  for(var i = 0; i < i2705.length; i += 2) {
  request.r(i2705[i + 0], i2705[i + 1], 2, i2704, '')
  }
  i2702.materialsMaskDisabled = i2704
  var i2707 = i2703[1]
  var i2706 = []
  for(var i = 0; i < i2707.length; i += 2) {
  request.r(i2707[i + 0], i2707[i + 1], 2, i2706, '')
  }
  i2702.materialsInsideMask = i2706
  var i2709 = i2703[2]
  var i2708 = []
  for(var i = 0; i < i2709.length; i += 2) {
  request.r(i2709[i + 0], i2709[i + 1], 2, i2708, '')
  }
  i2702.materialsOutsideMask = i2708
  return i2702
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh"] = function (request, data, root) {
  var i2710 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh' )
  var i2711 = data
  i2710.name = i2711[0]
  i2710.halfPrecision = !!i2711[1]
  i2710.useSimplification = !!i2711[2]
  i2710.useUInt32IndexFormat = !!i2711[3]
  i2710.vertexCount = i2711[4]
  i2710.aabb = i2711[5]
  var i2713 = i2711[6]
  var i2712 = []
  for(var i = 0; i < i2713.length; i += 1) {
    i2712.push( !!i2713[i + 0] );
  }
  i2710.streams = i2712
  i2710.vertices = i2711[7]
  var i2715 = i2711[8]
  var i2714 = []
  for(var i = 0; i < i2715.length; i += 1) {
    i2714.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh', i2715[i + 0]) );
  }
  i2710.subMeshes = i2714
  var i2717 = i2711[9]
  var i2716 = []
  for(var i = 0; i < i2717.length; i += 16) {
    i2716.push( new pc.Mat4().setData(i2717[i + 0], i2717[i + 1], i2717[i + 2], i2717[i + 3],  i2717[i + 4], i2717[i + 5], i2717[i + 6], i2717[i + 7],  i2717[i + 8], i2717[i + 9], i2717[i + 10], i2717[i + 11],  i2717[i + 12], i2717[i + 13], i2717[i + 14], i2717[i + 15]) );
  }
  i2710.bindposes = i2716
  var i2719 = i2711[10]
  var i2718 = []
  for(var i = 0; i < i2719.length; i += 1) {
    i2718.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape', i2719[i + 0]) );
  }
  i2710.blendShapes = i2718
  return i2710
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh"] = function (request, data, root) {
  var i2724 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh' )
  var i2725 = data
  i2724.triangles = i2725[0]
  return i2724
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape"] = function (request, data, root) {
  var i2730 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape' )
  var i2731 = data
  i2730.name = i2731[0]
  var i2733 = i2731[1]
  var i2732 = []
  for(var i = 0; i < i2733.length; i += 1) {
    i2732.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame', i2733[i + 0]) );
  }
  i2730.frames = i2732
  return i2730
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.Scene"] = function (request, data, root) {
  var i2734 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.Scene' )
  var i2735 = data
  i2734.name = i2735[0]
  i2734.index = i2735[1]
  i2734.startup = !!i2735[2]
  return i2734
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Camera"] = function (request, data, root) {
  var i2736 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Camera' )
  var i2737 = data
  i2736.aspect = i2737[0]
  i2736.orthographic = !!i2737[1]
  i2736.orthographicSize = i2737[2]
  i2736.backgroundColor = new pc.Color(i2737[3], i2737[4], i2737[5], i2737[6])
  i2736.nearClipPlane = i2737[7]
  i2736.farClipPlane = i2737[8]
  i2736.fieldOfView = i2737[9]
  i2736.depth = i2737[10]
  i2736.clearFlags = i2737[11]
  i2736.cullingMask = i2737[12]
  i2736.rect = i2737[13]
  request.r(i2737[14], i2737[15], 0, i2736, 'targetTexture')
  i2736.usePhysicalProperties = !!i2737[16]
  i2736.focalLength = i2737[17]
  i2736.sensorSize = new pc.Vec2( i2737[18], i2737[19] )
  i2736.lensShift = new pc.Vec2( i2737[20], i2737[21] )
  i2736.gateFit = i2737[22]
  i2736.commandBufferCount = i2737[23]
  i2736.cameraType = i2737[24]
  i2736.enabled = !!i2737[25]
  return i2736
}

Deserializers["CameraZoomController"] = function (request, data, root) {
  var i2738 = root || request.c( 'CameraZoomController' )
  var i2739 = data
  request.r(i2739[0], i2739[1], 0, i2738, 'cam')
  i2738.paddingWorld = i2739[2]
  i2738.gameplaySize = i2739[3]
  i2738.playOverviewSize = i2739[4]
  i2738.playCenterSize = i2739[5]
  i2738.overviewMin = i2739[6]
  i2738.overviewMax = i2739[7]
  i2738.overviewDuration = i2739[8]
  i2738.overviewHoldSeconds = i2739[9]
  i2738.duration = i2739[10]
  i2738.ease = new pc.AnimationCurve( { keys_flow: i2739[11] } )
  i2738.captureOriginOnFirstUse = !!i2739[12]
  i2738.returnDelay = i2739[13]
  i2738.returnDuration = i2739[14]
  i2738.returnEase = new pc.AnimationCurve( { keys_flow: i2739[15] } )
  return i2738
}

Deserializers["BoardPanController"] = function (request, data, root) {
  var i2740 = root || request.c( 'BoardPanController' )
  var i2741 = data
  i2740.enablePan = !!i2741[0]
  i2740.maxOffset = new pc.Vec2( i2741[1], i2741[2] )
  i2740.follow = i2741[3]
  i2740.inertia = i2741[4]
  request.r(i2741[5], i2741[6], 0, i2740, 'cam')
  i2740.dragStartThresholdPx = i2741[7]
  i2740.blockPanMask = UnityEngine.LayerMask.FromIntegerValue( i2741[8] )
  i2740.enableZoom = !!i2741[9]
  i2740.zoomSpeedMouse = i2741[10]
  i2740.zoomSpeedPinch = i2741[11]
  i2740.zoomLerp = i2741[12]
  i2740.fitMargin = i2741[13]
  i2740.maxZoomInMultiplier = i2741[14]
  return i2740
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystem"] = function (request, data, root) {
  var i2742 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystem' )
  var i2743 = data
  i2742.main = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule', i2743[0], i2742.main)
  i2742.colorBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule', i2743[1], i2742.colorBySpeed)
  i2742.colorOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule', i2743[2], i2742.colorOverLifetime)
  i2742.emission = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule', i2743[3], i2742.emission)
  i2742.rotationBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule', i2743[4], i2742.rotationBySpeed)
  i2742.rotationOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule', i2743[5], i2742.rotationOverLifetime)
  i2742.shape = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule', i2743[6], i2742.shape)
  i2742.sizeBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule', i2743[7], i2742.sizeBySpeed)
  i2742.sizeOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule', i2743[8], i2742.sizeOverLifetime)
  i2742.textureSheetAnimation = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule', i2743[9], i2742.textureSheetAnimation)
  i2742.velocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule', i2743[10], i2742.velocityOverLifetime)
  i2742.noise = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule', i2743[11], i2742.noise)
  i2742.inheritVelocity = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule', i2743[12], i2742.inheritVelocity)
  i2742.forceOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule', i2743[13], i2742.forceOverLifetime)
  i2742.limitVelocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule', i2743[14], i2742.limitVelocityOverLifetime)
  i2742.useAutoRandomSeed = !!i2743[15]
  i2742.randomSeed = i2743[16]
  return i2742
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule"] = function (request, data, root) {
  var i2744 = root || new pc.ParticleSystemMain()
  var i2745 = data
  i2744.duration = i2745[0]
  i2744.loop = !!i2745[1]
  i2744.prewarm = !!i2745[2]
  i2744.startDelay = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2745[3], i2744.startDelay)
  i2744.startLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2745[4], i2744.startLifetime)
  i2744.startSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2745[5], i2744.startSpeed)
  i2744.startSize3D = !!i2745[6]
  i2744.startSizeX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2745[7], i2744.startSizeX)
  i2744.startSizeY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2745[8], i2744.startSizeY)
  i2744.startSizeZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2745[9], i2744.startSizeZ)
  i2744.startRotation3D = !!i2745[10]
  i2744.startRotationX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2745[11], i2744.startRotationX)
  i2744.startRotationY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2745[12], i2744.startRotationY)
  i2744.startRotationZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2745[13], i2744.startRotationZ)
  i2744.startColor = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i2745[14], i2744.startColor)
  i2744.gravityModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2745[15], i2744.gravityModifier)
  i2744.simulationSpace = i2745[16]
  request.r(i2745[17], i2745[18], 0, i2744, 'customSimulationSpace')
  i2744.simulationSpeed = i2745[19]
  i2744.useUnscaledTime = !!i2745[20]
  i2744.scalingMode = i2745[21]
  i2744.playOnAwake = !!i2745[22]
  i2744.maxParticles = i2745[23]
  i2744.emitterVelocityMode = i2745[24]
  i2744.stopAction = i2745[25]
  return i2744
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve"] = function (request, data, root) {
  var i2746 = root || new pc.MinMaxCurve()
  var i2747 = data
  i2746.mode = i2747[0]
  i2746.curveMin = new pc.AnimationCurve( { keys_flow: i2747[1] } )
  i2746.curveMax = new pc.AnimationCurve( { keys_flow: i2747[2] } )
  i2746.curveMultiplier = i2747[3]
  i2746.constantMin = i2747[4]
  i2746.constantMax = i2747[5]
  return i2746
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient"] = function (request, data, root) {
  var i2748 = root || new pc.MinMaxGradient()
  var i2749 = data
  i2748.mode = i2749[0]
  i2748.gradientMin = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i2749[1], i2748.gradientMin)
  i2748.gradientMax = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i2749[2], i2748.gradientMax)
  i2748.colorMin = new pc.Color(i2749[3], i2749[4], i2749[5], i2749[6])
  i2748.colorMax = new pc.Color(i2749[7], i2749[8], i2749[9], i2749[10])
  return i2748
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient"] = function (request, data, root) {
  var i2750 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient' )
  var i2751 = data
  i2750.mode = i2751[0]
  var i2753 = i2751[1]
  var i2752 = []
  for(var i = 0; i < i2753.length; i += 1) {
    i2752.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey', i2753[i + 0]) );
  }
  i2750.colorKeys = i2752
  var i2755 = i2751[2]
  var i2754 = []
  for(var i = 0; i < i2755.length; i += 1) {
    i2754.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey', i2755[i + 0]) );
  }
  i2750.alphaKeys = i2754
  return i2750
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey"] = function (request, data, root) {
  var i2758 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey' )
  var i2759 = data
  i2758.color = new pc.Color(i2759[0], i2759[1], i2759[2], i2759[3])
  i2758.time = i2759[4]
  return i2758
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey"] = function (request, data, root) {
  var i2762 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey' )
  var i2763 = data
  i2762.alpha = i2763[0]
  i2762.time = i2763[1]
  return i2762
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule"] = function (request, data, root) {
  var i2764 = root || new pc.ParticleSystemColorBySpeed()
  var i2765 = data
  i2764.enabled = !!i2765[0]
  i2764.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i2765[1], i2764.color)
  i2764.range = new pc.Vec2( i2765[2], i2765[3] )
  return i2764
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule"] = function (request, data, root) {
  var i2766 = root || new pc.ParticleSystemColorOverLifetime()
  var i2767 = data
  i2766.enabled = !!i2767[0]
  i2766.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i2767[1], i2766.color)
  return i2766
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule"] = function (request, data, root) {
  var i2768 = root || new pc.ParticleSystemEmitter()
  var i2769 = data
  i2768.enabled = !!i2769[0]
  i2768.rateOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2769[1], i2768.rateOverTime)
  i2768.rateOverDistance = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2769[2], i2768.rateOverDistance)
  var i2771 = i2769[3]
  var i2770 = []
  for(var i = 0; i < i2771.length; i += 1) {
    i2770.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst', i2771[i + 0]) );
  }
  i2768.bursts = i2770
  return i2768
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst"] = function (request, data, root) {
  var i2774 = root || new pc.ParticleSystemBurst()
  var i2775 = data
  i2774.count = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2775[0], i2774.count)
  i2774.cycleCount = i2775[1]
  i2774.minCount = i2775[2]
  i2774.maxCount = i2775[3]
  i2774.repeatInterval = i2775[4]
  i2774.time = i2775[5]
  return i2774
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule"] = function (request, data, root) {
  var i2776 = root || new pc.ParticleSystemRotationBySpeed()
  var i2777 = data
  i2776.enabled = !!i2777[0]
  i2776.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2777[1], i2776.x)
  i2776.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2777[2], i2776.y)
  i2776.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2777[3], i2776.z)
  i2776.separateAxes = !!i2777[4]
  i2776.range = new pc.Vec2( i2777[5], i2777[6] )
  return i2776
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule"] = function (request, data, root) {
  var i2778 = root || new pc.ParticleSystemRotationOverLifetime()
  var i2779 = data
  i2778.enabled = !!i2779[0]
  i2778.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2779[1], i2778.x)
  i2778.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2779[2], i2778.y)
  i2778.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2779[3], i2778.z)
  i2778.separateAxes = !!i2779[4]
  return i2778
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule"] = function (request, data, root) {
  var i2780 = root || new pc.ParticleSystemShape()
  var i2781 = data
  i2780.enabled = !!i2781[0]
  i2780.shapeType = i2781[1]
  i2780.randomDirectionAmount = i2781[2]
  i2780.sphericalDirectionAmount = i2781[3]
  i2780.randomPositionAmount = i2781[4]
  i2780.alignToDirection = !!i2781[5]
  i2780.radius = i2781[6]
  i2780.radiusMode = i2781[7]
  i2780.radiusSpread = i2781[8]
  i2780.radiusSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2781[9], i2780.radiusSpeed)
  i2780.radiusThickness = i2781[10]
  i2780.angle = i2781[11]
  i2780.length = i2781[12]
  i2780.boxThickness = new pc.Vec3( i2781[13], i2781[14], i2781[15] )
  i2780.meshShapeType = i2781[16]
  request.r(i2781[17], i2781[18], 0, i2780, 'mesh')
  request.r(i2781[19], i2781[20], 0, i2780, 'meshRenderer')
  request.r(i2781[21], i2781[22], 0, i2780, 'skinnedMeshRenderer')
  i2780.useMeshMaterialIndex = !!i2781[23]
  i2780.meshMaterialIndex = i2781[24]
  i2780.useMeshColors = !!i2781[25]
  i2780.normalOffset = i2781[26]
  i2780.arc = i2781[27]
  i2780.arcMode = i2781[28]
  i2780.arcSpread = i2781[29]
  i2780.arcSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2781[30], i2780.arcSpeed)
  i2780.donutRadius = i2781[31]
  i2780.position = new pc.Vec3( i2781[32], i2781[33], i2781[34] )
  i2780.rotation = new pc.Vec3( i2781[35], i2781[36], i2781[37] )
  i2780.scale = new pc.Vec3( i2781[38], i2781[39], i2781[40] )
  return i2780
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule"] = function (request, data, root) {
  var i2782 = root || new pc.ParticleSystemSizeBySpeed()
  var i2783 = data
  i2782.enabled = !!i2783[0]
  i2782.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2783[1], i2782.x)
  i2782.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2783[2], i2782.y)
  i2782.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2783[3], i2782.z)
  i2782.separateAxes = !!i2783[4]
  i2782.range = new pc.Vec2( i2783[5], i2783[6] )
  return i2782
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule"] = function (request, data, root) {
  var i2784 = root || new pc.ParticleSystemSizeOverLifetime()
  var i2785 = data
  i2784.enabled = !!i2785[0]
  i2784.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2785[1], i2784.x)
  i2784.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2785[2], i2784.y)
  i2784.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2785[3], i2784.z)
  i2784.separateAxes = !!i2785[4]
  return i2784
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule"] = function (request, data, root) {
  var i2786 = root || new pc.ParticleSystemTextureSheetAnimation()
  var i2787 = data
  i2786.enabled = !!i2787[0]
  i2786.mode = i2787[1]
  i2786.animation = i2787[2]
  i2786.numTilesX = i2787[3]
  i2786.numTilesY = i2787[4]
  i2786.useRandomRow = !!i2787[5]
  i2786.frameOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2787[6], i2786.frameOverTime)
  i2786.startFrame = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2787[7], i2786.startFrame)
  i2786.cycleCount = i2787[8]
  i2786.rowIndex = i2787[9]
  i2786.flipU = i2787[10]
  i2786.flipV = i2787[11]
  i2786.spriteCount = i2787[12]
  var i2789 = i2787[13]
  var i2788 = []
  for(var i = 0; i < i2789.length; i += 2) {
  request.r(i2789[i + 0], i2789[i + 1], 2, i2788, '')
  }
  i2786.sprites = i2788
  return i2786
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule"] = function (request, data, root) {
  var i2792 = root || new pc.ParticleSystemVelocityOverLifetime()
  var i2793 = data
  i2792.enabled = !!i2793[0]
  i2792.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2793[1], i2792.x)
  i2792.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2793[2], i2792.y)
  i2792.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2793[3], i2792.z)
  i2792.radial = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2793[4], i2792.radial)
  i2792.speedModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2793[5], i2792.speedModifier)
  i2792.space = i2793[6]
  i2792.orbitalX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2793[7], i2792.orbitalX)
  i2792.orbitalY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2793[8], i2792.orbitalY)
  i2792.orbitalZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2793[9], i2792.orbitalZ)
  i2792.orbitalOffsetX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2793[10], i2792.orbitalOffsetX)
  i2792.orbitalOffsetY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2793[11], i2792.orbitalOffsetY)
  i2792.orbitalOffsetZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2793[12], i2792.orbitalOffsetZ)
  return i2792
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule"] = function (request, data, root) {
  var i2794 = root || new pc.ParticleSystemNoise()
  var i2795 = data
  i2794.enabled = !!i2795[0]
  i2794.separateAxes = !!i2795[1]
  i2794.strengthX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2795[2], i2794.strengthX)
  i2794.strengthY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2795[3], i2794.strengthY)
  i2794.strengthZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2795[4], i2794.strengthZ)
  i2794.frequency = i2795[5]
  i2794.damping = !!i2795[6]
  i2794.octaveCount = i2795[7]
  i2794.octaveMultiplier = i2795[8]
  i2794.octaveScale = i2795[9]
  i2794.quality = i2795[10]
  i2794.scrollSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2795[11], i2794.scrollSpeed)
  i2794.scrollSpeedMultiplier = i2795[12]
  i2794.remapEnabled = !!i2795[13]
  i2794.remapX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2795[14], i2794.remapX)
  i2794.remapY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2795[15], i2794.remapY)
  i2794.remapZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2795[16], i2794.remapZ)
  i2794.positionAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2795[17], i2794.positionAmount)
  i2794.rotationAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2795[18], i2794.rotationAmount)
  i2794.sizeAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2795[19], i2794.sizeAmount)
  return i2794
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule"] = function (request, data, root) {
  var i2796 = root || new pc.ParticleSystemInheritVelocity()
  var i2797 = data
  i2796.enabled = !!i2797[0]
  i2796.mode = i2797[1]
  i2796.curve = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2797[2], i2796.curve)
  return i2796
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule"] = function (request, data, root) {
  var i2798 = root || new pc.ParticleSystemForceOverLifetime()
  var i2799 = data
  i2798.enabled = !!i2799[0]
  i2798.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2799[1], i2798.x)
  i2798.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2799[2], i2798.y)
  i2798.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2799[3], i2798.z)
  i2798.space = i2799[4]
  i2798.randomized = !!i2799[5]
  return i2798
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule"] = function (request, data, root) {
  var i2800 = root || new pc.ParticleSystemLimitVelocityOverLifetime()
  var i2801 = data
  i2800.enabled = !!i2801[0]
  i2800.limit = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2801[1], i2800.limit)
  i2800.limitX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2801[2], i2800.limitX)
  i2800.limitY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2801[3], i2800.limitY)
  i2800.limitZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2801[4], i2800.limitZ)
  i2800.dampen = i2801[5]
  i2800.separateAxes = !!i2801[6]
  i2800.space = i2801[7]
  i2800.drag = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2801[8], i2800.drag)
  i2800.multiplyDragByParticleSize = !!i2801[9]
  i2800.multiplyDragByParticleVelocity = !!i2801[10]
  return i2800
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer"] = function (request, data, root) {
  var i2802 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer' )
  var i2803 = data
  request.r(i2803[0], i2803[1], 0, i2802, 'mesh')
  i2802.meshCount = i2803[2]
  i2802.activeVertexStreamsCount = i2803[3]
  i2802.alignment = i2803[4]
  i2802.renderMode = i2803[5]
  i2802.sortMode = i2803[6]
  i2802.lengthScale = i2803[7]
  i2802.velocityScale = i2803[8]
  i2802.cameraVelocityScale = i2803[9]
  i2802.normalDirection = i2803[10]
  i2802.sortingFudge = i2803[11]
  i2802.minParticleSize = i2803[12]
  i2802.maxParticleSize = i2803[13]
  i2802.pivot = new pc.Vec3( i2803[14], i2803[15], i2803[16] )
  request.r(i2803[17], i2803[18], 0, i2802, 'trailMaterial')
  i2802.applyActiveColorSpace = !!i2803[19]
  i2802.enabled = !!i2803[20]
  request.r(i2803[21], i2803[22], 0, i2802, 'sharedMaterial')
  var i2805 = i2803[23]
  var i2804 = []
  for(var i = 0; i < i2805.length; i += 2) {
  request.r(i2805[i + 0], i2805[i + 1], 2, i2804, '')
  }
  i2802.sharedMaterials = i2804
  i2802.receiveShadows = !!i2803[24]
  i2802.shadowCastingMode = i2803[25]
  i2802.sortingLayerID = i2803[26]
  i2802.sortingOrder = i2803[27]
  i2802.lightmapIndex = i2803[28]
  i2802.lightmapSceneIndex = i2803[29]
  i2802.lightmapScaleOffset = new pc.Vec4( i2803[30], i2803[31], i2803[32], i2803[33] )
  i2802.lightProbeUsage = i2803[34]
  i2802.reflectionProbeUsage = i2803[35]
  return i2802
}

Deserializers["UnityEngine.EventSystems.EventSystem"] = function (request, data, root) {
  var i2806 = root || request.c( 'UnityEngine.EventSystems.EventSystem' )
  var i2807 = data
  request.r(i2807[0], i2807[1], 0, i2806, 'm_FirstSelected')
  i2806.m_sendNavigationEvents = !!i2807[2]
  i2806.m_DragThreshold = i2807[3]
  return i2806
}

Deserializers["UnityEngine.InputSystem.UI.InputSystemUIInputModule"] = function (request, data, root) {
  var i2808 = root || request.c( 'UnityEngine.InputSystem.UI.InputSystemUIInputModule' )
  var i2809 = data
  i2808.m_MoveRepeatDelay = i2809[0]
  i2808.m_MoveRepeatRate = i2809[1]
  request.r(i2809[2], i2809[3], 0, i2808, 'm_XRTrackingOrigin')
  request.r(i2809[4], i2809[5], 0, i2808, 'm_ActionsAsset')
  request.r(i2809[6], i2809[7], 0, i2808, 'm_PointAction')
  request.r(i2809[8], i2809[9], 0, i2808, 'm_MoveAction')
  request.r(i2809[10], i2809[11], 0, i2808, 'm_SubmitAction')
  request.r(i2809[12], i2809[13], 0, i2808, 'm_CancelAction')
  request.r(i2809[14], i2809[15], 0, i2808, 'm_LeftClickAction')
  request.r(i2809[16], i2809[17], 0, i2808, 'm_MiddleClickAction')
  request.r(i2809[18], i2809[19], 0, i2808, 'm_RightClickAction')
  request.r(i2809[20], i2809[21], 0, i2808, 'm_ScrollWheelAction')
  request.r(i2809[22], i2809[23], 0, i2808, 'm_TrackedDevicePositionAction')
  request.r(i2809[24], i2809[25], 0, i2808, 'm_TrackedDeviceOrientationAction')
  i2808.m_DeselectOnBackgroundClick = !!i2809[26]
  i2808.m_PointerBehavior = i2809[27]
  i2808.m_CursorLockBehavior = i2809[28]
  i2808.m_ScrollDeltaPerTick = i2809[29]
  i2808.m_SendPointerHoverToParent = !!i2809[30]
  return i2808
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Canvas"] = function (request, data, root) {
  var i2810 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Canvas' )
  var i2811 = data
  i2810.planeDistance = i2811[0]
  i2810.referencePixelsPerUnit = i2811[1]
  i2810.isFallbackOverlay = !!i2811[2]
  i2810.renderMode = i2811[3]
  i2810.renderOrder = i2811[4]
  i2810.sortingLayerName = i2811[5]
  i2810.sortingOrder = i2811[6]
  i2810.scaleFactor = i2811[7]
  request.r(i2811[8], i2811[9], 0, i2810, 'worldCamera')
  i2810.overrideSorting = !!i2811[10]
  i2810.pixelPerfect = !!i2811[11]
  i2810.targetDisplay = i2811[12]
  i2810.overridePixelPerfect = !!i2811[13]
  i2810.enabled = !!i2811[14]
  return i2810
}

Deserializers["UnityEngine.UI.CanvasScaler"] = function (request, data, root) {
  var i2812 = root || request.c( 'UnityEngine.UI.CanvasScaler' )
  var i2813 = data
  i2812.m_UiScaleMode = i2813[0]
  i2812.m_ReferencePixelsPerUnit = i2813[1]
  i2812.m_ScaleFactor = i2813[2]
  i2812.m_ReferenceResolution = new pc.Vec2( i2813[3], i2813[4] )
  i2812.m_ScreenMatchMode = i2813[5]
  i2812.m_MatchWidthOrHeight = i2813[6]
  i2812.m_PhysicalUnit = i2813[7]
  i2812.m_FallbackScreenDPI = i2813[8]
  i2812.m_DefaultSpriteDPI = i2813[9]
  i2812.m_DynamicPixelsPerUnit = i2813[10]
  i2812.m_PresetInfoIsWorld = !!i2813[11]
  return i2812
}

Deserializers["UnityEngine.UI.GraphicRaycaster"] = function (request, data, root) {
  var i2814 = root || request.c( 'UnityEngine.UI.GraphicRaycaster' )
  var i2815 = data
  i2814.m_IgnoreReversedGraphics = !!i2815[0]
  i2814.m_BlockingObjects = i2815[1]
  i2814.m_BlockingMask = UnityEngine.LayerMask.FromIntegerValue( i2815[2] )
  return i2814
}

Deserializers["UIManager"] = function (request, data, root) {
  var i2816 = root || request.c( 'UIManager' )
  var i2817 = data
  request.r(i2817[0], i2817[1], 0, i2816, 'parent')
  return i2816
}

Deserializers["TabTransitionController"] = function (request, data, root) {
  var i2818 = root || request.c( 'TabTransitionController' )
  var i2819 = data
  request.r(i2819[0], i2819[1], 0, i2818, 'panelContainer')
  request.r(i2819[2], i2819[3], 0, i2818, 'lockPanelGO')
  request.r(i2819[4], i2819[5], 0, i2818, 'homePanelGO')
  request.r(i2819[6], i2819[7], 0, i2818, 'calendarPanelGO')
  request.r(i2819[8], i2819[9], 0, i2818, 'lockSlider')
  request.r(i2819[10], i2819[11], 0, i2818, 'homeSlider')
  request.r(i2819[12], i2819[13], 0, i2818, 'calendarSlider')
  i2818.startTab = i2819[14]
  return i2818
}

Deserializers["GameManagerTemp"] = function (request, data, root) {
  var i2820 = root || request.c( 'GameManagerTemp' )
  var i2821 = data
  request.r(i2821[0], i2821[1], 0, i2820, 'particle1')
  request.r(i2821[2], i2821[3], 0, i2820, 'particle2')
  request.r(i2821[4], i2821[5], 0, i2820, 'particle3')
  i2820.delayBetweenParticles = i2821[6]
  return i2820
}

Deserializers["UIBoot"] = function (request, data, root) {
  var i2822 = root || request.c( 'UIBoot' )
  var i2823 = data
  return i2822
}

Deserializers["Level_0"] = function (request, data, root) {
  var i2824 = root || request.c( 'Level_0' )
  var i2825 = data
  request.r(i2825[0], i2825[1], 0, i2824, 'targetA')
  request.r(i2825[2], i2825[3], 0, i2824, 'targetB')
  request.r(i2825[4], i2825[5], 0, i2824, 'targetC')
  i2824.lineLayer = UnityEngine.LayerMask.FromIntegerValue( i2825[6] )
  return i2824
}

Deserializers["GridManager"] = function (request, data, root) {
  var i2826 = root || request.c( 'GridManager' )
  var i2827 = data
  i2826.width = i2827[0]
  i2826.height = i2827[1]
  i2826.cellSize = i2827[2]
  i2826.origin = new pc.Vec2( i2827[3], i2827[4] )
  i2826.drawGizmos = !!i2827[5]
  i2826.drawRuntimeGrid = !!i2827[6]
  i2826.lineWidth = i2827[7]
  i2826.gridSortingOrder = i2827[8]
  request.r(i2827[9], i2827[10], 0, i2826, 'lineMaterial')
  i2826.runtimeDotsOnly = !!i2827[11]
  i2826.dotSize = i2827[12]
  request.r(i2827[13], i2827[14], 0, i2826, 'dotSprite')
  i2826.dotSortingOrder = i2827[15]
  i2826.dotColor = new pc.Color(i2827[16], i2827[17], i2827[18], i2827[19])
  i2826.drawRuntimeBackground = !!i2827[20]
  i2826.runtimeBackgroundColor = new pc.Color(i2827[21], i2827[22], i2827[23], i2827[24])
  i2826.runtimeBackgroundPaddingCells = i2827[25]
  i2826.runtimeBackgroundSortingOrder = i2827[26]
  i2826.winDotTargetCellFill = i2827[27]
  i2826.winDotScaleDuration = i2827[28]
  i2826.winDotWaveDuration = i2827[29]
  i2826.winDotScaleCurve = new pc.AnimationCurve( { keys_flow: i2827[30] } )
  return i2826
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SpriteRenderer"] = function (request, data, root) {
  var i2828 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SpriteRenderer' )
  var i2829 = data
  i2828.color = new pc.Color(i2829[0], i2829[1], i2829[2], i2829[3])
  request.r(i2829[4], i2829[5], 0, i2828, 'sprite')
  i2828.flipX = !!i2829[6]
  i2828.flipY = !!i2829[7]
  i2828.drawMode = i2829[8]
  i2828.size = new pc.Vec2( i2829[9], i2829[10] )
  i2828.tileMode = i2829[11]
  i2828.adaptiveModeThreshold = i2829[12]
  i2828.maskInteraction = i2829[13]
  i2828.spriteSortPoint = i2829[14]
  i2828.enabled = !!i2829[15]
  request.r(i2829[16], i2829[17], 0, i2828, 'sharedMaterial')
  var i2831 = i2829[18]
  var i2830 = []
  for(var i = 0; i < i2831.length; i += 2) {
  request.r(i2831[i + 0], i2831[i + 1], 2, i2830, '')
  }
  i2828.sharedMaterials = i2830
  i2828.receiveShadows = !!i2829[19]
  i2828.shadowCastingMode = i2829[20]
  i2828.sortingLayerID = i2829[21]
  i2828.sortingOrder = i2829[22]
  i2828.lightmapIndex = i2829[23]
  i2828.lightmapSceneIndex = i2829[24]
  i2828.lightmapScaleOffset = new pc.Vec4( i2829[25], i2829[26], i2829[27], i2829[28] )
  i2828.lightProbeUsage = i2829[29]
  i2828.reflectionProbeUsage = i2829[30]
  return i2828
}

Deserializers["GridWavyLineMesh"] = function (request, data, root) {
  var i2832 = root || request.c( 'GridWavyLineMesh' )
  var i2833 = data
  request.r(i2833[0], i2833[1], 0, i2832, 'grid')
  request.r(i2833[2], i2833[3], 0, i2832, 'meshFilter')
  request.r(i2833[4], i2833[5], 0, i2832, 'meshRenderer')
  request.r(i2833[6], i2833[7], 0, i2832, 'poly')
  request.r(i2833[8], i2833[9], 0, i2832, 'destroyRoot')
  request.r(i2833[10], i2833[11], 0, i2832, 'headPrefab')
  request.r(i2833[12], i2833[13], 0, i2832, 'head')
  i2832.headForwardOffsetCells = i2833[14]
  i2832.headSideOffsetCells = i2833[15]
  i2832.rotateHeadAlongDirection = !!i2833[16]
  i2832.headYOffsetWorld = i2833[17]
  i2832.headDownAlongLineCells = i2833[18]
  i2832.roundStartCap = !!i2833[19]
  i2832.startCapSegments = i2833[20]
  i2832.startCapRadiusMul = i2833[21]
  var i2835 = i2833[22]
  var i2834 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Vector2Int')))
  for(var i = 0; i < i2835.length; i += 2) {
    i2834.add(new pc.Vec2( i2835[i + 0], i2835[i + 1] ));
  }
  i2832.turnCells = i2834
  i2832.lineWidth = i2833[23]
  request.r(i2833[24], i2833[25], 0, i2832, 'material')
  i2832.showBlockedOutline = !!i2833[26]
  i2832.startFade = !!i2833[27]
  i2832.fadeStartLengthCells = i2833[28]
  i2832.fadeStartAlpha = i2833[29]
  i2832.fadeCurve = i2833[30]
  i2832.amplitudeCells = i2833[31]
  i2832.wavelengthCells = i2833[32]
  i2832.phase = i2833[33]
  i2832.uniformWave = !!i2833[34]
  i2832.uniformPhase = i2833[35]
  i2832.samplesPerCell = i2833[36]
  i2832.cornerRadiusCells = i2833[37]
  i2832.cornerSegments = i2833[38]
  i2832.cornerProtectCells = i2833[39]
  i2832.cornerProtectCurve = i2833[40]
  i2832.waveSmoothIters = i2833[41]
  i2832.cornerAmpMul = i2833[42]
  i2832.cornerSharpness = i2833[43]
  i2832.dampTailWaveWhileMoving = !!i2833[44]
  i2832.movingTailWaveAmpMul = i2833[45]
  i2832.movingTailWaveLengthCells = i2833[46]
  i2832.moveOnClick = !!i2833[47]
  i2832.moveSpeedCellsPerSec = i2833[48]
  i2832.moveSpeedMultiplier = i2833[49]
  i2832.smoothMovement = !!i2833[50]
  i2832.moveAccelerationCellsPerSec2 = i2833[51]
  i2832.moveDecelerationCellsPerSec2 = i2833[52]
  i2832.minMoveSpeedRatio = i2833[53]
  i2832.smoothMoveDistanceCells = i2833[54]
  i2832.returnAccelerationCellsPerSec2 = i2833[55]
  i2832.returnDecelerationCellsPerSec2 = i2833[56]
  i2832.moveForever = !!i2833[57]
  i2832.extraOutCells = i2833[58]
  i2832.destroyAfterMove = !!i2833[59]
  i2832.destroyDelay = i2833[60]
  i2832.blockIfAhead = !!i2833[61]
  i2832.lineLayerMask = UnityEngine.LayerMask.FromIntegerValue( i2833[62] )
  i2832.probeAheadCells = i2833[63]
  i2832.probeRadiusMul = i2833[64]
  i2832.returnToStartOnBlock = !!i2833[65]
  i2832.returnSpeedCellsPerSec = i2833[66]
  i2832.returnStopEpsCells = i2833[67]
  i2832.headAngleOffset = i2833[68]
  i2832.flipHeadWhenLeft = !!i2833[69]
  i2832.spineFacesLeftByDefault = !!i2833[70]
  i2832.maxSampleCount = i2833[71]
  i2832.colliderRebuildHzWhileMoving = i2833[72]
  i2832.blockCheckHzWhileMoving = i2833[73]
  i2832.tapMaxDuration = i2833[74]
  i2832.tapMaxMovePx = i2833[75]
  return i2832
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings"] = function (request, data, root) {
  var i2838 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings' )
  var i2839 = data
  i2838.ambientIntensity = i2839[0]
  i2838.reflectionIntensity = i2839[1]
  i2838.ambientMode = i2839[2]
  i2838.ambientLight = new pc.Color(i2839[3], i2839[4], i2839[5], i2839[6])
  i2838.ambientSkyColor = new pc.Color(i2839[7], i2839[8], i2839[9], i2839[10])
  i2838.ambientGroundColor = new pc.Color(i2839[11], i2839[12], i2839[13], i2839[14])
  i2838.ambientEquatorColor = new pc.Color(i2839[15], i2839[16], i2839[17], i2839[18])
  i2838.fogColor = new pc.Color(i2839[19], i2839[20], i2839[21], i2839[22])
  i2838.fogEndDistance = i2839[23]
  i2838.fogStartDistance = i2839[24]
  i2838.fogDensity = i2839[25]
  i2838.fog = !!i2839[26]
  request.r(i2839[27], i2839[28], 0, i2838, 'skybox')
  i2838.fogMode = i2839[29]
  var i2841 = i2839[30]
  var i2840 = []
  for(var i = 0; i < i2841.length; i += 1) {
    i2840.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap', i2841[i + 0]) );
  }
  i2838.lightmaps = i2840
  i2838.lightProbes = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes', i2839[31], i2838.lightProbes)
  i2838.lightmapsMode = i2839[32]
  i2838.mixedBakeMode = i2839[33]
  i2838.environmentLightingMode = i2839[34]
  i2838.ambientProbe = new pc.SphericalHarmonicsL2(i2839[35])
  request.r(i2839[36], i2839[37], 0, i2838, 'customReflection')
  request.r(i2839[38], i2839[39], 0, i2838, 'defaultReflection')
  i2838.defaultReflectionMode = i2839[40]
  i2838.defaultReflectionResolution = i2839[41]
  i2838.sunLightObjectId = i2839[42]
  i2838.pixelLightCount = i2839[43]
  i2838.defaultReflectionHDR = !!i2839[44]
  i2838.hasLightDataAsset = !!i2839[45]
  i2838.hasManualGenerate = !!i2839[46]
  return i2838
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap"] = function (request, data, root) {
  var i2844 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap' )
  var i2845 = data
  request.r(i2845[0], i2845[1], 0, i2844, 'lightmapColor')
  request.r(i2845[2], i2845[3], 0, i2844, 'lightmapDirection')
  request.r(i2845[4], i2845[5], 0, i2844, 'shadowMask')
  return i2844
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes"] = function (request, data, root) {
  var i2846 = root || new UnityEngine.LightProbes()
  var i2847 = data
  return i2846
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader"] = function (request, data, root) {
  var i2854 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader' )
  var i2855 = data
  var i2857 = i2855[0]
  var i2856 = new (System.Collections.Generic.List$1(Bridge.ns('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError')))
  for(var i = 0; i < i2857.length; i += 1) {
    i2856.add(request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError', i2857[i + 0]));
  }
  i2854.ShaderCompilationErrors = i2856
  i2854.name = i2855[1]
  i2854.guid = i2855[2]
  var i2859 = i2855[3]
  var i2858 = []
  for(var i = 0; i < i2859.length; i += 1) {
    i2858.push( i2859[i + 0] );
  }
  i2854.shaderDefinedKeywords = i2858
  var i2861 = i2855[4]
  var i2860 = []
  for(var i = 0; i < i2861.length; i += 1) {
    i2860.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass', i2861[i + 0]) );
  }
  i2854.passes = i2860
  var i2863 = i2855[5]
  var i2862 = []
  for(var i = 0; i < i2863.length; i += 1) {
    i2862.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass', i2863[i + 0]) );
  }
  i2854.usePasses = i2862
  var i2865 = i2855[6]
  var i2864 = []
  for(var i = 0; i < i2865.length; i += 1) {
    i2864.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue', i2865[i + 0]) );
  }
  i2854.defaultParameterValues = i2864
  request.r(i2855[7], i2855[8], 0, i2854, 'unityFallbackShader')
  i2854.readDepth = !!i2855[9]
  i2854.hasDepthOnlyPass = !!i2855[10]
  i2854.isCreatedByShaderGraph = !!i2855[11]
  i2854.disableBatching = !!i2855[12]
  i2854.compiled = !!i2855[13]
  return i2854
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError"] = function (request, data, root) {
  var i2868 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError' )
  var i2869 = data
  i2868.shaderName = i2869[0]
  i2868.errorMessage = i2869[1]
  return i2868
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass"] = function (request, data, root) {
  var i2872 = root || new pc.UnityShaderPass()
  var i2873 = data
  i2872.id = i2873[0]
  i2872.subShaderIndex = i2873[1]
  i2872.name = i2873[2]
  i2872.passType = i2873[3]
  i2872.grabPassTextureName = i2873[4]
  i2872.usePass = !!i2873[5]
  i2872.zTest = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2873[6], i2872.zTest)
  i2872.zWrite = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2873[7], i2872.zWrite)
  i2872.culling = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2873[8], i2872.culling)
  i2872.blending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i2873[9], i2872.blending)
  i2872.alphaBlending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i2873[10], i2872.alphaBlending)
  i2872.colorWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2873[11], i2872.colorWriteMask)
  i2872.offsetUnits = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2873[12], i2872.offsetUnits)
  i2872.offsetFactor = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2873[13], i2872.offsetFactor)
  i2872.stencilRef = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2873[14], i2872.stencilRef)
  i2872.stencilReadMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2873[15], i2872.stencilReadMask)
  i2872.stencilWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2873[16], i2872.stencilWriteMask)
  i2872.stencilOp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i2873[17], i2872.stencilOp)
  i2872.stencilOpFront = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i2873[18], i2872.stencilOpFront)
  i2872.stencilOpBack = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i2873[19], i2872.stencilOpBack)
  var i2875 = i2873[20]
  var i2874 = []
  for(var i = 0; i < i2875.length; i += 1) {
    i2874.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag', i2875[i + 0]) );
  }
  i2872.tags = i2874
  var i2877 = i2873[21]
  var i2876 = []
  for(var i = 0; i < i2877.length; i += 1) {
    i2876.push( i2877[i + 0] );
  }
  i2872.passDefinedKeywords = i2876
  var i2879 = i2873[22]
  var i2878 = []
  for(var i = 0; i < i2879.length; i += 1) {
    i2878.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup', i2879[i + 0]) );
  }
  i2872.passDefinedKeywordGroups = i2878
  var i2881 = i2873[23]
  var i2880 = []
  for(var i = 0; i < i2881.length; i += 1) {
    i2880.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i2881[i + 0]) );
  }
  i2872.variants = i2880
  var i2883 = i2873[24]
  var i2882 = []
  for(var i = 0; i < i2883.length; i += 1) {
    i2882.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i2883[i + 0]) );
  }
  i2872.excludedVariants = i2882
  i2872.hasDepthReader = !!i2873[25]
  return i2872
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value"] = function (request, data, root) {
  var i2884 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value' )
  var i2885 = data
  i2884.val = i2885[0]
  i2884.name = i2885[1]
  return i2884
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending"] = function (request, data, root) {
  var i2886 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending' )
  var i2887 = data
  i2886.src = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2887[0], i2886.src)
  i2886.dst = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2887[1], i2886.dst)
  i2886.op = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2887[2], i2886.op)
  return i2886
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp"] = function (request, data, root) {
  var i2888 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp' )
  var i2889 = data
  i2888.pass = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2889[0], i2888.pass)
  i2888.fail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2889[1], i2888.fail)
  i2888.zFail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2889[2], i2888.zFail)
  i2888.comp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2889[3], i2888.comp)
  return i2888
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag"] = function (request, data, root) {
  var i2892 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag' )
  var i2893 = data
  i2892.name = i2893[0]
  i2892.value = i2893[1]
  return i2892
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup"] = function (request, data, root) {
  var i2896 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup' )
  var i2897 = data
  var i2899 = i2897[0]
  var i2898 = []
  for(var i = 0; i < i2899.length; i += 1) {
    i2898.push( i2899[i + 0] );
  }
  i2896.keywords = i2898
  i2896.hasDiscard = !!i2897[1]
  return i2896
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant"] = function (request, data, root) {
  var i2902 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant' )
  var i2903 = data
  i2902.passId = i2903[0]
  i2902.subShaderIndex = i2903[1]
  var i2905 = i2903[2]
  var i2904 = []
  for(var i = 0; i < i2905.length; i += 1) {
    i2904.push( i2905[i + 0] );
  }
  i2902.keywords = i2904
  i2902.vertexProgram = i2903[3]
  i2902.fragmentProgram = i2903[4]
  i2902.exportedForWebGl2 = !!i2903[5]
  i2902.readDepth = !!i2903[6]
  return i2902
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass"] = function (request, data, root) {
  var i2908 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass' )
  var i2909 = data
  request.r(i2909[0], i2909[1], 0, i2908, 'shader')
  i2908.pass = i2909[2]
  return i2908
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue"] = function (request, data, root) {
  var i2912 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue' )
  var i2913 = data
  i2912.name = i2913[0]
  i2912.type = i2913[1]
  i2912.value = new pc.Vec4( i2913[2], i2913[3], i2913[4], i2913[5] )
  i2912.textureValue = i2913[6]
  i2912.shaderPropertyFlag = i2913[7]
  return i2912
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Sprite"] = function (request, data, root) {
  var i2914 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Sprite' )
  var i2915 = data
  i2914.name = i2915[0]
  request.r(i2915[1], i2915[2], 0, i2914, 'texture')
  i2914.aabb = i2915[3]
  i2914.vertices = i2915[4]
  i2914.triangles = i2915[5]
  i2914.textureRect = UnityEngine.Rect.MinMaxRect(i2915[6], i2915[7], i2915[8], i2915[9])
  i2914.packedRect = UnityEngine.Rect.MinMaxRect(i2915[10], i2915[11], i2915[12], i2915[13])
  i2914.border = new pc.Vec4( i2915[14], i2915[15], i2915[16], i2915[17] )
  i2914.transparency = i2915[18]
  i2914.bounds = i2915[19]
  i2914.pixelsPerUnit = i2915[20]
  i2914.textureWidth = i2915[21]
  i2914.textureHeight = i2915[22]
  i2914.nativeSize = new pc.Vec2( i2915[23], i2915[24] )
  i2914.pivot = new pc.Vec2( i2915[25], i2915[26] )
  i2914.textureRectOffset = new pc.Vec2( i2915[27], i2915[28] )
  return i2914
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font"] = function (request, data, root) {
  var i2916 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font' )
  var i2917 = data
  i2916.name = i2917[0]
  i2916.ascent = i2917[1]
  i2916.originalLineHeight = i2917[2]
  i2916.fontSize = i2917[3]
  var i2919 = i2917[4]
  var i2918 = []
  for(var i = 0; i < i2919.length; i += 1) {
    i2918.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo', i2919[i + 0]) );
  }
  i2916.characterInfo = i2918
  request.r(i2917[5], i2917[6], 0, i2916, 'texture')
  i2916.originalFontSize = i2917[7]
  return i2916
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo"] = function (request, data, root) {
  var i2922 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo' )
  var i2923 = data
  i2922.index = i2923[0]
  i2922.advance = i2923[1]
  i2922.bearing = i2923[2]
  i2922.glyphWidth = i2923[3]
  i2922.glyphHeight = i2923[4]
  i2922.minX = i2923[5]
  i2922.maxX = i2923[6]
  i2922.minY = i2923[7]
  i2922.maxY = i2923[8]
  i2922.uvBottomLeftX = i2923[9]
  i2922.uvBottomLeftY = i2923[10]
  i2922.uvBottomRightX = i2923[11]
  i2922.uvBottomRightY = i2923[12]
  i2922.uvTopLeftX = i2923[13]
  i2922.uvTopLeftY = i2923[14]
  i2922.uvTopRightX = i2923[15]
  i2922.uvTopRightY = i2923[16]
  return i2922
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.TextAsset"] = function (request, data, root) {
  var i2924 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.TextAsset' )
  var i2925 = data
  i2924.name = i2925[0]
  i2924.bytes64 = i2925[1]
  i2924.data = i2925[2]
  return i2924
}

Deserializers["UnityEngine.InputSystem.InputActionAsset"] = function (request, data, root) {
  var i2926 = root || request.c( 'UnityEngine.InputSystem.InputActionAsset' )
  var i2927 = data
  var i2929 = i2927[0]
  var i2928 = []
  for(var i = 0; i < i2929.length; i += 1) {
    i2928.push( request.d('UnityEngine.InputSystem.InputActionMap', i2929[i + 0]) );
  }
  i2926.m_ActionMaps = i2928
  var i2931 = i2927[1]
  var i2930 = []
  for(var i = 0; i < i2931.length; i += 1) {
    i2930.push( request.d('UnityEngine.InputSystem.InputControlScheme', i2931[i + 0]) );
  }
  i2926.m_ControlSchemes = i2930
  i2926.m_IsProjectWide = !!i2927[2]
  return i2926
}

Deserializers["UnityEngine.InputSystem.InputActionMap"] = function (request, data, root) {
  var i2934 = root || request.c( 'UnityEngine.InputSystem.InputActionMap' )
  var i2935 = data
  i2934.m_Name = i2935[0]
  i2934.m_Id = i2935[1]
  request.r(i2935[2], i2935[3], 0, i2934, 'm_Asset')
  var i2937 = i2935[4]
  var i2936 = []
  for(var i = 0; i < i2937.length; i += 1) {
    i2936.push( request.d('UnityEngine.InputSystem.InputAction', i2937[i + 0]) );
  }
  i2934.m_Actions = i2936
  var i2939 = i2935[5]
  var i2938 = []
  for(var i = 0; i < i2939.length; i += 1) {
    i2938.push( request.d('UnityEngine.InputSystem.InputBinding', i2939[i + 0]) );
  }
  i2934.m_Bindings = i2938
  return i2934
}

Deserializers["UnityEngine.InputSystem.InputAction"] = function (request, data, root) {
  var i2942 = root || request.c( 'UnityEngine.InputSystem.InputAction' )
  var i2943 = data
  i2942.m_Name = i2943[0]
  i2942.m_Type = i2943[1]
  i2942.m_ExpectedControlType = i2943[2]
  i2942.m_Id = i2943[3]
  i2942.m_Processors = i2943[4]
  i2942.m_Interactions = i2943[5]
  var i2945 = i2943[6]
  var i2944 = []
  for(var i = 0; i < i2945.length; i += 1) {
    i2944.push( request.d('UnityEngine.InputSystem.InputBinding', i2945[i + 0]) );
  }
  i2942.m_SingletonActionBindings = i2944
  i2942.m_Flags = i2943[7]
  return i2942
}

Deserializers["UnityEngine.InputSystem.InputBinding"] = function (request, data, root) {
  var i2948 = root || request.c( 'UnityEngine.InputSystem.InputBinding' )
  var i2949 = data
  i2948.m_Name = i2949[0]
  i2948.m_Id = i2949[1]
  i2948.m_Path = i2949[2]
  i2948.m_Interactions = i2949[3]
  i2948.m_Processors = i2949[4]
  i2948.m_Groups = i2949[5]
  i2948.m_Action = i2949[6]
  i2948.m_Flags = i2949[7]
  return i2948
}

Deserializers["UnityEngine.InputSystem.InputControlScheme"] = function (request, data, root) {
  var i2952 = root || request.c( 'UnityEngine.InputSystem.InputControlScheme' )
  var i2953 = data
  i2952.m_Name = i2953[0]
  i2952.m_BindingGroup = i2953[1]
  var i2955 = i2953[2]
  var i2954 = []
  for(var i = 0; i < i2955.length; i += 1) {
    i2954.push( request.d('UnityEngine.InputSystem.InputControlScheme+DeviceRequirement', i2955[i + 0]) );
  }
  i2952.m_DeviceRequirements = i2954
  return i2952
}

Deserializers["UnityEngine.InputSystem.InputControlScheme+DeviceRequirement"] = function (request, data, root) {
  var i2958 = root || request.c( 'UnityEngine.InputSystem.InputControlScheme+DeviceRequirement' )
  var i2959 = data
  i2958.m_ControlPath = i2959[0]
  i2958.m_Flags = i2959[1]
  return i2958
}

Deserializers["UnityEngine.InputSystem.InputActionReference"] = function (request, data, root) {
  var i2960 = root || request.c( 'UnityEngine.InputSystem.InputActionReference' )
  var i2961 = data
  request.r(i2961[0], i2961[1], 0, i2960, 'm_Asset')
  i2960.m_ActionId = i2961[2]
  return i2960
}

Deserializers["Spine.Unity.SkeletonDataAsset"] = function (request, data, root) {
  var i2962 = root || request.c( 'Spine.Unity.SkeletonDataAsset' )
  var i2963 = data
  var i2965 = i2963[0]
  var i2964 = []
  for(var i = 0; i < i2965.length; i += 2) {
  request.r(i2965[i + 0], i2965[i + 1], 2, i2964, '')
  }
  i2962.atlasAssets = i2964
  i2962.scale = i2963[1]
  request.r(i2963[2], i2963[3], 0, i2962, 'skeletonJSON')
  i2962.isUpgradingBlendModeMaterials = !!i2963[4]
  i2962.blendModeMaterials = request.d('Spine.Unity.BlendModeMaterials', i2963[5], i2962.blendModeMaterials)
  var i2967 = i2963[6]
  var i2966 = new (System.Collections.Generic.List$1(Bridge.ns('Spine.Unity.SkeletonDataModifierAsset')))
  for(var i = 0; i < i2967.length; i += 2) {
  request.r(i2967[i + 0], i2967[i + 1], 1, i2966, '')
  }
  i2962.skeletonDataModifiers = i2966
  var i2969 = i2963[7]
  var i2968 = []
  for(var i = 0; i < i2969.length; i += 1) {
    i2968.push( i2969[i + 0] );
  }
  i2962.fromAnimation = i2968
  var i2971 = i2963[8]
  var i2970 = []
  for(var i = 0; i < i2971.length; i += 1) {
    i2970.push( i2971[i + 0] );
  }
  i2962.toAnimation = i2970
  i2962.duration = i2963[9]
  i2962.defaultMix = i2963[10]
  request.r(i2963[11], i2963[12], 0, i2962, 'controller')
  return i2962
}

Deserializers["Spine.Unity.BlendModeMaterials"] = function (request, data, root) {
  var i2974 = root || request.c( 'Spine.Unity.BlendModeMaterials' )
  var i2975 = data
  i2974.applyAdditiveMaterial = !!i2975[0]
  var i2977 = i2975[1]
  var i2976 = new (System.Collections.Generic.List$1(Bridge.ns('Spine.Unity.BlendModeMaterials+ReplacementMaterial')))
  for(var i = 0; i < i2977.length; i += 1) {
    i2976.add(request.d('Spine.Unity.BlendModeMaterials+ReplacementMaterial', i2977[i + 0]));
  }
  i2974.additiveMaterials = i2976
  var i2979 = i2975[2]
  var i2978 = new (System.Collections.Generic.List$1(Bridge.ns('Spine.Unity.BlendModeMaterials+ReplacementMaterial')))
  for(var i = 0; i < i2979.length; i += 1) {
    i2978.add(request.d('Spine.Unity.BlendModeMaterials+ReplacementMaterial', i2979[i + 0]));
  }
  i2974.multiplyMaterials = i2978
  var i2981 = i2975[3]
  var i2980 = new (System.Collections.Generic.List$1(Bridge.ns('Spine.Unity.BlendModeMaterials+ReplacementMaterial')))
  for(var i = 0; i < i2981.length; i += 1) {
    i2980.add(request.d('Spine.Unity.BlendModeMaterials+ReplacementMaterial', i2981[i + 0]));
  }
  i2974.screenMaterials = i2980
  i2974.requiresBlendModeMaterials = !!i2975[4]
  return i2974
}

Deserializers["Spine.Unity.BlendModeMaterials+ReplacementMaterial"] = function (request, data, root) {
  var i2984 = root || request.c( 'Spine.Unity.BlendModeMaterials+ReplacementMaterial' )
  var i2985 = data
  i2984.pageName = i2985[0]
  request.r(i2985[1], i2985[2], 0, i2984, 'material')
  return i2984
}

Deserializers["Spine.Unity.SpineAtlasAsset"] = function (request, data, root) {
  var i2988 = root || request.c( 'Spine.Unity.SpineAtlasAsset' )
  var i2989 = data
  request.r(i2989[0], i2989[1], 0, i2988, 'atlasFile')
  var i2991 = i2989[2]
  var i2990 = []
  for(var i = 0; i < i2991.length; i += 2) {
  request.r(i2991[i + 0], i2991[i + 1], 2, i2990, '')
  }
  i2988.materials = i2990
  return i2988
}

Deserializers["MonthlyArtConfig"] = function (request, data, root) {
  var i2992 = root || request.c( 'MonthlyArtConfig' )
  var i2993 = data
  var i2995 = i2993[0]
  var i2994 = []
  for(var i = 0; i < i2995.length; i += 1) {
    i2994.push( request.d('MonthlyArtConfig+MonthArt', i2995[i + 0]) );
  }
  i2992.months = i2994
  return i2992
}

Deserializers["MonthlyArtConfig+MonthArt"] = function (request, data, root) {
  var i2998 = root || request.c( 'MonthlyArtConfig+MonthArt' )
  var i2999 = data
  request.r(i2999[0], i2999[1], 0, i2998, 'baseSprite')
  request.r(i2999[2], i2999[3], 0, i2998, 'fillSprite')
  return i2998
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources"] = function (request, data, root) {
  var i3000 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources' )
  var i3001 = data
  var i3003 = i3001[0]
  var i3002 = []
  for(var i = 0; i < i3003.length; i += 1) {
    i3002.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Resources+File', i3003[i + 0]) );
  }
  i3000.files = i3002
  i3000.componentToPrefabIds = i3001[1]
  return i3000
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources+File"] = function (request, data, root) {
  var i3006 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources+File' )
  var i3007 = data
  i3006.path = i3007[0]
  request.r(i3007[1], i3007[2], 0, i3006, 'unityObject')
  return i3006
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings"] = function (request, data, root) {
  var i3008 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings' )
  var i3009 = data
  var i3011 = i3009[0]
  var i3010 = []
  for(var i = 0; i < i3011.length; i += 1) {
    i3010.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder', i3011[i + 0]) );
  }
  i3008.scriptsExecutionOrder = i3010
  var i3013 = i3009[1]
  var i3012 = []
  for(var i = 0; i < i3013.length; i += 1) {
    i3012.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer', i3013[i + 0]) );
  }
  i3008.sortingLayers = i3012
  var i3015 = i3009[2]
  var i3014 = []
  for(var i = 0; i < i3015.length; i += 1) {
    i3014.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer', i3015[i + 0]) );
  }
  i3008.cullingLayers = i3014
  i3008.timeSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings', i3009[3], i3008.timeSettings)
  i3008.physicsSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings', i3009[4], i3008.physicsSettings)
  i3008.physics2DSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings', i3009[5], i3008.physics2DSettings)
  i3008.qualitySettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i3009[6], i3008.qualitySettings)
  i3008.enableRealtimeShadows = !!i3009[7]
  i3008.enableAutoInstancing = !!i3009[8]
  i3008.enableStaticBatching = !!i3009[9]
  i3008.enableDynamicBatching = !!i3009[10]
  i3008.usePreservativeDynamicBatching = !!i3009[11]
  i3008.lightmapEncodingQuality = i3009[12]
  i3008.desiredColorSpace = i3009[13]
  var i3017 = i3009[14]
  var i3016 = []
  for(var i = 0; i < i3017.length; i += 1) {
    i3016.push( i3017[i + 0] );
  }
  i3008.allTags = i3016
  return i3008
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder"] = function (request, data, root) {
  var i3020 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder' )
  var i3021 = data
  i3020.name = i3021[0]
  i3020.value = i3021[1]
  return i3020
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer"] = function (request, data, root) {
  var i3024 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer' )
  var i3025 = data
  i3024.id = i3025[0]
  i3024.name = i3025[1]
  i3024.value = i3025[2]
  return i3024
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer"] = function (request, data, root) {
  var i3028 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer' )
  var i3029 = data
  i3028.id = i3029[0]
  i3028.name = i3029[1]
  return i3028
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings"] = function (request, data, root) {
  var i3030 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings' )
  var i3031 = data
  i3030.fixedDeltaTime = i3031[0]
  i3030.maximumDeltaTime = i3031[1]
  i3030.timeScale = i3031[2]
  i3030.maximumParticleTimestep = i3031[3]
  return i3030
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings"] = function (request, data, root) {
  var i3032 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings' )
  var i3033 = data
  i3032.gravity = new pc.Vec3( i3033[0], i3033[1], i3033[2] )
  i3032.defaultSolverIterations = i3033[3]
  i3032.bounceThreshold = i3033[4]
  i3032.autoSyncTransforms = !!i3033[5]
  i3032.autoSimulation = !!i3033[6]
  var i3035 = i3033[7]
  var i3034 = []
  for(var i = 0; i < i3035.length; i += 1) {
    i3034.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask', i3035[i + 0]) );
  }
  i3032.collisionMatrix = i3034
  return i3032
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask"] = function (request, data, root) {
  var i3038 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask' )
  var i3039 = data
  i3038.enabled = !!i3039[0]
  i3038.layerId = i3039[1]
  i3038.otherLayerId = i3039[2]
  return i3038
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings"] = function (request, data, root) {
  var i3040 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings' )
  var i3041 = data
  request.r(i3041[0], i3041[1], 0, i3040, 'material')
  i3040.gravity = new pc.Vec2( i3041[2], i3041[3] )
  i3040.positionIterations = i3041[4]
  i3040.velocityIterations = i3041[5]
  i3040.velocityThreshold = i3041[6]
  i3040.maxLinearCorrection = i3041[7]
  i3040.maxAngularCorrection = i3041[8]
  i3040.maxTranslationSpeed = i3041[9]
  i3040.maxRotationSpeed = i3041[10]
  i3040.baumgarteScale = i3041[11]
  i3040.baumgarteTOIScale = i3041[12]
  i3040.timeToSleep = i3041[13]
  i3040.linearSleepTolerance = i3041[14]
  i3040.angularSleepTolerance = i3041[15]
  i3040.defaultContactOffset = i3041[16]
  i3040.autoSimulation = !!i3041[17]
  i3040.queriesHitTriggers = !!i3041[18]
  i3040.queriesStartInColliders = !!i3041[19]
  i3040.callbacksOnDisable = !!i3041[20]
  i3040.reuseCollisionCallbacks = !!i3041[21]
  i3040.autoSyncTransforms = !!i3041[22]
  var i3043 = i3041[23]
  var i3042 = []
  for(var i = 0; i < i3043.length; i += 1) {
    i3042.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask', i3043[i + 0]) );
  }
  i3040.collisionMatrix = i3042
  return i3040
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask"] = function (request, data, root) {
  var i3046 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask' )
  var i3047 = data
  i3046.enabled = !!i3047[0]
  i3046.layerId = i3047[1]
  i3046.otherLayerId = i3047[2]
  return i3046
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.QualitySettings"] = function (request, data, root) {
  var i3048 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.QualitySettings' )
  var i3049 = data
  var i3051 = i3049[0]
  var i3050 = []
  for(var i = 0; i < i3051.length; i += 1) {
    i3050.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i3051[i + 0]) );
  }
  i3048.qualityLevels = i3050
  var i3053 = i3049[1]
  var i3052 = []
  for(var i = 0; i < i3053.length; i += 1) {
    i3052.push( i3053[i + 0] );
  }
  i3048.names = i3052
  i3048.shadows = i3049[2]
  i3048.anisotropicFiltering = i3049[3]
  i3048.antiAliasing = i3049[4]
  i3048.lodBias = i3049[5]
  i3048.shadowCascades = i3049[6]
  i3048.shadowDistance = i3049[7]
  i3048.shadowmaskMode = i3049[8]
  i3048.shadowProjection = i3049[9]
  i3048.shadowResolution = i3049[10]
  i3048.softParticles = !!i3049[11]
  i3048.softVegetation = !!i3049[12]
  i3048.activeColorSpace = i3049[13]
  i3048.desiredColorSpace = i3049[14]
  i3048.masterTextureLimit = i3049[15]
  i3048.maxQueuedFrames = i3049[16]
  i3048.particleRaycastBudget = i3049[17]
  i3048.pixelLightCount = i3049[18]
  i3048.realtimeReflectionProbes = !!i3049[19]
  i3048.shadowCascade2Split = i3049[20]
  i3048.shadowCascade4Split = new pc.Vec3( i3049[21], i3049[22], i3049[23] )
  i3048.streamingMipmapsActive = !!i3049[24]
  i3048.vSyncCount = i3049[25]
  i3048.asyncUploadBufferSize = i3049[26]
  i3048.asyncUploadTimeSlice = i3049[27]
  i3048.billboardsFaceCameraPosition = !!i3049[28]
  i3048.shadowNearPlaneOffset = i3049[29]
  i3048.streamingMipmapsMemoryBudget = i3049[30]
  i3048.maximumLODLevel = i3049[31]
  i3048.streamingMipmapsAddAllCameras = !!i3049[32]
  i3048.streamingMipmapsMaxLevelReduction = i3049[33]
  i3048.streamingMipmapsRenderersPerFrame = i3049[34]
  i3048.resolutionScalingFixedDPIFactor = i3049[35]
  i3048.streamingMipmapsMaxFileIORequests = i3049[36]
  i3048.currentQualityLevel = i3049[37]
  return i3048
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame"] = function (request, data, root) {
  var i3058 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame' )
  var i3059 = data
  i3058.weight = i3059[0]
  i3058.vertices = i3059[1]
  i3058.normals = i3059[2]
  i3058.tangents = i3059[3]
  return i3058
}

Deserializers.fields = {"Luna.Unity.DTO.UnityEngine.Textures.Texture2D":{"name":0,"width":1,"height":2,"mipmapCount":3,"anisoLevel":4,"filterMode":5,"hdr":6,"format":7,"wrapMode":8,"alphaIsTransparency":9,"alphaSource":10,"graphicsFormat":11,"sRGBTexture":12,"desiredColorSpace":13,"wrapU":14,"wrapV":15},"Luna.Unity.DTO.UnityEngine.Assets.Material":{"name":0,"shader":1,"renderQueue":3,"enableInstancing":4,"floatParameters":5,"colorParameters":6,"vectorParameters":7,"textureParameters":8,"materialFlags":9},"Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag":{"name":0,"enabled":1},"Luna.Unity.DTO.UnityEngine.Components.RectTransform":{"pivot":0,"anchorMin":2,"anchorMax":4,"sizeDelta":6,"anchoredPosition3D":8,"rotation":11,"scale":15},"Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer":{"cullTransparentMesh":0},"Luna.Unity.DTO.UnityEngine.Scene.GameObject":{"name":0,"tagId":1,"enabled":2,"isStatic":3,"layer":4},"Luna.Unity.DTO.UnityEngine.Components.Transform":{"position":0,"scale":3,"rotation":6},"Luna.Unity.DTO.UnityEngine.Components.MeshFilter":{"sharedMesh":0},"Luna.Unity.DTO.UnityEngine.Components.MeshRenderer":{"additionalVertexStreams":0,"enabled":2,"sharedMaterial":3,"sharedMaterials":5,"receiveShadows":6,"shadowCastingMode":7,"sortingLayerID":8,"sortingOrder":9,"lightmapIndex":10,"lightmapSceneIndex":11,"lightmapScaleOffset":12,"lightProbeUsage":16,"reflectionProbeUsage":17},"Luna.Unity.DTO.UnityEngine.Assets.Mesh":{"name":0,"halfPrecision":1,"useSimplification":2,"useUInt32IndexFormat":3,"vertexCount":4,"aabb":5,"streams":6,"vertices":7,"subMeshes":8,"bindposes":9,"blendShapes":10},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh":{"triangles":0},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape":{"name":0,"frames":1},"Luna.Unity.DTO.UnityEngine.Scene.Scene":{"name":0,"index":1,"startup":2},"Luna.Unity.DTO.UnityEngine.Components.Camera":{"aspect":0,"orthographic":1,"orthographicSize":2,"backgroundColor":3,"nearClipPlane":7,"farClipPlane":8,"fieldOfView":9,"depth":10,"clearFlags":11,"cullingMask":12,"rect":13,"targetTexture":14,"usePhysicalProperties":16,"focalLength":17,"sensorSize":18,"lensShift":20,"gateFit":22,"commandBufferCount":23,"cameraType":24,"enabled":25},"Luna.Unity.DTO.UnityEngine.Components.ParticleSystem":{"main":0,"colorBySpeed":1,"colorOverLifetime":2,"emission":3,"rotationBySpeed":4,"rotationOverLifetime":5,"shape":6,"sizeBySpeed":7,"sizeOverLifetime":8,"textureSheetAnimation":9,"velocityOverLifetime":10,"noise":11,"inheritVelocity":12,"forceOverLifetime":13,"limitVelocityOverLifetime":14,"useAutoRandomSeed":15,"randomSeed":16},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule":{"duration":0,"loop":1,"prewarm":2,"startDelay":3,"startLifetime":4,"startSpeed":5,"startSize3D":6,"startSizeX":7,"startSizeY":8,"startSizeZ":9,"startRotation3D":10,"startRotationX":11,"startRotationY":12,"startRotationZ":13,"startColor":14,"gravityModifier":15,"simulationSpace":16,"customSimulationSpace":17,"simulationSpeed":19,"useUnscaledTime":20,"scalingMode":21,"playOnAwake":22,"maxParticles":23,"emitterVelocityMode":24,"stopAction":25},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve":{"mode":0,"curveMin":1,"curveMax":2,"curveMultiplier":3,"constantMin":4,"constantMax":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient":{"mode":0,"gradientMin":1,"gradientMax":2,"colorMin":3,"colorMax":7},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient":{"mode":0,"colorKeys":1,"alphaKeys":2},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey":{"color":0,"time":4},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey":{"alpha":0,"time":1},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule":{"enabled":0,"color":1,"range":2},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule":{"enabled":0,"color":1},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule":{"enabled":0,"rateOverTime":1,"rateOverDistance":2,"bursts":3},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst":{"count":0,"cycleCount":1,"minCount":2,"maxCount":3,"repeatInterval":4,"time":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4,"range":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule":{"enabled":0,"shapeType":1,"randomDirectionAmount":2,"sphericalDirectionAmount":3,"randomPositionAmount":4,"alignToDirection":5,"radius":6,"radiusMode":7,"radiusSpread":8,"radiusSpeed":9,"radiusThickness":10,"angle":11,"length":12,"boxThickness":13,"meshShapeType":16,"mesh":17,"meshRenderer":19,"skinnedMeshRenderer":21,"useMeshMaterialIndex":23,"meshMaterialIndex":24,"useMeshColors":25,"normalOffset":26,"arc":27,"arcMode":28,"arcSpread":29,"arcSpeed":30,"donutRadius":31,"position":32,"rotation":35,"scale":38},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4,"range":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule":{"enabled":0,"mode":1,"animation":2,"numTilesX":3,"numTilesY":4,"useRandomRow":5,"frameOverTime":6,"startFrame":7,"cycleCount":8,"rowIndex":9,"flipU":10,"flipV":11,"spriteCount":12,"sprites":13},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"radial":4,"speedModifier":5,"space":6,"orbitalX":7,"orbitalY":8,"orbitalZ":9,"orbitalOffsetX":10,"orbitalOffsetY":11,"orbitalOffsetZ":12},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule":{"enabled":0,"separateAxes":1,"strengthX":2,"strengthY":3,"strengthZ":4,"frequency":5,"damping":6,"octaveCount":7,"octaveMultiplier":8,"octaveScale":9,"quality":10,"scrollSpeed":11,"scrollSpeedMultiplier":12,"remapEnabled":13,"remapX":14,"remapY":15,"remapZ":16,"positionAmount":17,"rotationAmount":18,"sizeAmount":19},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule":{"enabled":0,"mode":1,"curve":2},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"space":4,"randomized":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule":{"enabled":0,"limit":1,"limitX":2,"limitY":3,"limitZ":4,"dampen":5,"separateAxes":6,"space":7,"drag":8,"multiplyDragByParticleSize":9,"multiplyDragByParticleVelocity":10},"Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer":{"mesh":0,"meshCount":2,"activeVertexStreamsCount":3,"alignment":4,"renderMode":5,"sortMode":6,"lengthScale":7,"velocityScale":8,"cameraVelocityScale":9,"normalDirection":10,"sortingFudge":11,"minParticleSize":12,"maxParticleSize":13,"pivot":14,"trailMaterial":17,"applyActiveColorSpace":19,"enabled":20,"sharedMaterial":21,"sharedMaterials":23,"receiveShadows":24,"shadowCastingMode":25,"sortingLayerID":26,"sortingOrder":27,"lightmapIndex":28,"lightmapSceneIndex":29,"lightmapScaleOffset":30,"lightProbeUsage":34,"reflectionProbeUsage":35},"Luna.Unity.DTO.UnityEngine.Components.Canvas":{"planeDistance":0,"referencePixelsPerUnit":1,"isFallbackOverlay":2,"renderMode":3,"renderOrder":4,"sortingLayerName":5,"sortingOrder":6,"scaleFactor":7,"worldCamera":8,"overrideSorting":10,"pixelPerfect":11,"targetDisplay":12,"overridePixelPerfect":13,"enabled":14},"Luna.Unity.DTO.UnityEngine.Components.SpriteRenderer":{"color":0,"sprite":4,"flipX":6,"flipY":7,"drawMode":8,"size":9,"tileMode":11,"adaptiveModeThreshold":12,"maskInteraction":13,"spriteSortPoint":14,"enabled":15,"sharedMaterial":16,"sharedMaterials":18,"receiveShadows":19,"shadowCastingMode":20,"sortingLayerID":21,"sortingOrder":22,"lightmapIndex":23,"lightmapSceneIndex":24,"lightmapScaleOffset":25,"lightProbeUsage":29,"reflectionProbeUsage":30},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings":{"ambientIntensity":0,"reflectionIntensity":1,"ambientMode":2,"ambientLight":3,"ambientSkyColor":7,"ambientGroundColor":11,"ambientEquatorColor":15,"fogColor":19,"fogEndDistance":23,"fogStartDistance":24,"fogDensity":25,"fog":26,"skybox":27,"fogMode":29,"lightmaps":30,"lightProbes":31,"lightmapsMode":32,"mixedBakeMode":33,"environmentLightingMode":34,"ambientProbe":35,"customReflection":36,"defaultReflection":38,"defaultReflectionMode":40,"defaultReflectionResolution":41,"sunLightObjectId":42,"pixelLightCount":43,"defaultReflectionHDR":44,"hasLightDataAsset":45,"hasManualGenerate":46},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap":{"lightmapColor":0,"lightmapDirection":2,"shadowMask":4},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes":{"bakedProbes":0,"positions":1,"hullRays":2,"tetrahedra":3,"neighbours":4,"matrices":5},"Luna.Unity.DTO.UnityEngine.Assets.Shader":{"ShaderCompilationErrors":0,"name":1,"guid":2,"shaderDefinedKeywords":3,"passes":4,"usePasses":5,"defaultParameterValues":6,"unityFallbackShader":7,"readDepth":9,"hasDepthOnlyPass":10,"isCreatedByShaderGraph":11,"disableBatching":12,"compiled":13},"Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError":{"shaderName":0,"errorMessage":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass":{"id":0,"subShaderIndex":1,"name":2,"passType":3,"grabPassTextureName":4,"usePass":5,"zTest":6,"zWrite":7,"culling":8,"blending":9,"alphaBlending":10,"colorWriteMask":11,"offsetUnits":12,"offsetFactor":13,"stencilRef":14,"stencilReadMask":15,"stencilWriteMask":16,"stencilOp":17,"stencilOpFront":18,"stencilOpBack":19,"tags":20,"passDefinedKeywords":21,"passDefinedKeywordGroups":22,"variants":23,"excludedVariants":24,"hasDepthReader":25},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value":{"val":0,"name":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending":{"src":0,"dst":1,"op":2},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp":{"pass":0,"fail":1,"zFail":2,"comp":3},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup":{"keywords":0,"hasDiscard":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant":{"passId":0,"subShaderIndex":1,"keywords":2,"vertexProgram":3,"fragmentProgram":4,"exportedForWebGl2":5,"readDepth":6},"Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass":{"shader":0,"pass":2},"Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue":{"name":0,"type":1,"value":2,"textureValue":6,"shaderPropertyFlag":7},"Luna.Unity.DTO.UnityEngine.Textures.Sprite":{"name":0,"texture":1,"aabb":3,"vertices":4,"triangles":5,"textureRect":6,"packedRect":10,"border":14,"transparency":18,"bounds":19,"pixelsPerUnit":20,"textureWidth":21,"textureHeight":22,"nativeSize":23,"pivot":25,"textureRectOffset":27},"Luna.Unity.DTO.UnityEngine.Assets.Font":{"name":0,"ascent":1,"originalLineHeight":2,"fontSize":3,"characterInfo":4,"texture":5,"originalFontSize":7},"Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo":{"index":0,"advance":1,"bearing":2,"glyphWidth":3,"glyphHeight":4,"minX":5,"maxX":6,"minY":7,"maxY":8,"uvBottomLeftX":9,"uvBottomLeftY":10,"uvBottomRightX":11,"uvBottomRightY":12,"uvTopLeftX":13,"uvTopLeftY":14,"uvTopRightX":15,"uvTopRightY":16},"Luna.Unity.DTO.UnityEngine.Assets.TextAsset":{"name":0,"bytes64":1,"data":2},"Luna.Unity.DTO.UnityEngine.Assets.Resources":{"files":0,"componentToPrefabIds":1},"Luna.Unity.DTO.UnityEngine.Assets.Resources+File":{"path":0,"unityObject":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings":{"scriptsExecutionOrder":0,"sortingLayers":1,"cullingLayers":2,"timeSettings":3,"physicsSettings":4,"physics2DSettings":5,"qualitySettings":6,"enableRealtimeShadows":7,"enableAutoInstancing":8,"enableStaticBatching":9,"enableDynamicBatching":10,"usePreservativeDynamicBatching":11,"lightmapEncodingQuality":12,"desiredColorSpace":13,"allTags":14},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer":{"id":0,"name":1,"value":2},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer":{"id":0,"name":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings":{"fixedDeltaTime":0,"maximumDeltaTime":1,"timeScale":2,"maximumParticleTimestep":3},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings":{"gravity":0,"defaultSolverIterations":3,"bounceThreshold":4,"autoSyncTransforms":5,"autoSimulation":6,"collisionMatrix":7},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask":{"enabled":0,"layerId":1,"otherLayerId":2},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings":{"material":0,"gravity":2,"positionIterations":4,"velocityIterations":5,"velocityThreshold":6,"maxLinearCorrection":7,"maxAngularCorrection":8,"maxTranslationSpeed":9,"maxRotationSpeed":10,"baumgarteScale":11,"baumgarteTOIScale":12,"timeToSleep":13,"linearSleepTolerance":14,"angularSleepTolerance":15,"defaultContactOffset":16,"autoSimulation":17,"queriesHitTriggers":18,"queriesStartInColliders":19,"callbacksOnDisable":20,"reuseCollisionCallbacks":21,"autoSyncTransforms":22,"collisionMatrix":23},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask":{"enabled":0,"layerId":1,"otherLayerId":2},"Luna.Unity.DTO.UnityEngine.Assets.QualitySettings":{"qualityLevels":0,"names":1,"shadows":2,"anisotropicFiltering":3,"antiAliasing":4,"lodBias":5,"shadowCascades":6,"shadowDistance":7,"shadowmaskMode":8,"shadowProjection":9,"shadowResolution":10,"softParticles":11,"softVegetation":12,"activeColorSpace":13,"desiredColorSpace":14,"masterTextureLimit":15,"maxQueuedFrames":16,"particleRaycastBudget":17,"pixelLightCount":18,"realtimeReflectionProbes":19,"shadowCascade2Split":20,"shadowCascade4Split":21,"streamingMipmapsActive":24,"vSyncCount":25,"asyncUploadBufferSize":26,"asyncUploadTimeSlice":27,"billboardsFaceCameraPosition":28,"shadowNearPlaneOffset":29,"streamingMipmapsMemoryBudget":30,"maximumLODLevel":31,"streamingMipmapsAddAllCameras":32,"streamingMipmapsMaxLevelReduction":33,"streamingMipmapsRenderersPerFrame":34,"resolutionScalingFixedDPIFactor":35,"streamingMipmapsMaxFileIORequests":36,"currentQualityLevel":37},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame":{"weight":0,"vertices":1,"normals":2,"tangents":3}}

Deserializers.requiredComponents = {"55":[56],"57":[56],"58":[56],"59":[56],"60":[56],"61":[56],"62":[63],"64":[31],"65":[66],"67":[66],"68":[66],"69":[66],"70":[66],"71":[66],"72":[66],"73":[74],"75":[74],"76":[74],"77":[74],"78":[74],"79":[74],"80":[74],"81":[74],"82":[74],"83":[74],"84":[74],"85":[74],"86":[74],"87":[31],"88":[29],"89":[90],"91":[90],"41":[1],"51":[28,29],"92":[93],"94":[95],"96":[29,28],"97":[95],"98":[95],"99":[100],"101":[100],"102":[95],"103":[104],"105":[50],"106":[104],"107":[1],"108":[1],"43":[41],"4":[2,1],"109":[1],"42":[41],"21":[1],"110":[1],"26":[1],"111":[1],"112":[1],"113":[1],"20":[1],"19":[1],"114":[1],"115":[2,1],"116":[1],"117":[1],"18":[1],"118":[1],"9":[2,1],"119":[1],"120":[37],"121":[37],"122":[37],"123":[37],"124":[31],"125":[31],"38":[37],"126":[41],"127":[128],"129":[31],"130":[1],"30":[28,29],"15":[2,1],"131":[132,28,29],"95":[28,29],"133":[29,28],"134":[66],"135":[74],"136":[137],"138":[100],"139":[28,29],"140":[1],"141":[29,1],"142":[1,2],"143":[1],"144":[2,1],"145":[29],"146":[2,1],"147":[1],"148":[104]}

Deserializers.types = ["UnityEngine.Shader","UnityEngine.RectTransform","UnityEngine.CanvasRenderer","UnityEngine.EventSystems.UIBehaviour","UnityEngine.UI.Image","UnityEngine.Sprite","UnityEngine.MonoBehaviour","PanelLock","UIPanelSlider","UnityEngine.UI.Text","UnityEngine.Font","UnityEngine.UI.Outline","PanelHome","HomeLevelItemUI","UnityEngine.UI.Button","Spine.Unity.SkeletonGraphic","Spine.Unity.SkeletonDataAsset","UnityEngine.Material","UnityEngine.UI.ScrollRect","UnityEngine.UI.Mask","UnityEngine.UI.VerticalLayoutGroup","UnityEngine.UI.ContentSizeFitter","UnityEngine.Texture2D","PanelCalendar","MonthlyArtConfig","UnityEngine.GameObject","UnityEngine.UI.HorizontalLayoutGroup","UnityEngine.Transform","UnityEngine.MeshFilter","UnityEngine.MeshRenderer","Spine.Unity.SkeletonAnimation","UnityEngine.Camera","UnityEngine.AudioListener","CameraZoomController","BoardPanController","UnityEngine.ParticleSystem","UnityEngine.ParticleSystemRenderer","UnityEngine.EventSystems.EventSystem","UnityEngine.InputSystem.UI.InputSystemUIInputModule","UnityEngine.InputSystem.InputActionAsset","UnityEngine.InputSystem.InputActionReference","UnityEngine.Canvas","UnityEngine.UI.CanvasScaler","UnityEngine.UI.GraphicRaycaster","UIManager","TabTransitionController","GameManagerTemp","UIBoot","Level_0","GridManager","UnityEngine.SpriteRenderer","GridWavyLineMesh","UnityEngine.Mesh","Spine.Unity.SpineAtlasAsset","UnityEngine.TextAsset","UnityEngine.AudioLowPassFilter","UnityEngine.AudioBehaviour","UnityEngine.AudioHighPassFilter","UnityEngine.AudioReverbFilter","UnityEngine.AudioDistortionFilter","UnityEngine.AudioEchoFilter","UnityEngine.AudioChorusFilter","UnityEngine.Cloth","UnityEngine.SkinnedMeshRenderer","UnityEngine.FlareLayer","UnityEngine.ConstantForce","UnityEngine.Rigidbody","UnityEngine.Joint","UnityEngine.HingeJoint","UnityEngine.SpringJoint","UnityEngine.FixedJoint","UnityEngine.CharacterJoint","UnityEngine.ConfigurableJoint","UnityEngine.CompositeCollider2D","UnityEngine.Rigidbody2D","UnityEngine.Joint2D","UnityEngine.AnchoredJoint2D","UnityEngine.SpringJoint2D","UnityEngine.DistanceJoint2D","UnityEngine.FrictionJoint2D","UnityEngine.HingeJoint2D","UnityEngine.RelativeJoint2D","UnityEngine.SliderJoint2D","UnityEngine.TargetJoint2D","UnityEngine.FixedJoint2D","UnityEngine.WheelJoint2D","UnityEngine.ConstantForce2D","UnityEngine.StreamingController","UnityEngine.TextMesh","UnityEngine.Tilemaps.TilemapRenderer","UnityEngine.Tilemaps.Tilemap","UnityEngine.Tilemaps.TilemapCollider2D","Spine.Unity.Examples.BasicPlatformerController","UnityEngine.CharacterController","Spine.Unity.Examples.SkeletonGhost","Spine.Unity.SkeletonRenderer","Spine.Unity.Examples.RenderExistingMesh","Spine.Unity.Examples.SkeletonRagdoll","Spine.Unity.Examples.SkeletonRagdoll2D","Spine.Unity.Examples.SkeletonUtilityEyeConstraint","Spine.Unity.SkeletonUtilityBone","Spine.Unity.Examples.SkeletonUtilityGroundConstraint","Spine.Unity.Examples.SpineGauge","Unity.VisualScripting.SceneVariables","Unity.VisualScripting.Variables","UnityEngine.U2D.Animation.SpriteSkin","Unity.VisualScripting.ScriptMachine","UnityEngine.UI.Dropdown","UnityEngine.UI.Graphic","UnityEngine.UI.AspectRatioFitter","UnityEngine.UI.GridLayoutGroup","UnityEngine.UI.HorizontalOrVerticalLayoutGroup","UnityEngine.UI.LayoutElement","UnityEngine.UI.LayoutGroup","UnityEngine.UI.MaskableGraphic","UnityEngine.UI.RawImage","UnityEngine.UI.RectMask2D","UnityEngine.UI.Scrollbar","UnityEngine.UI.Slider","UnityEngine.UI.Toggle","UnityEngine.EventSystems.BaseInputModule","UnityEngine.EventSystems.PointerInputModule","UnityEngine.EventSystems.StandaloneInputModule","UnityEngine.EventSystems.TouchInputModule","UnityEngine.EventSystems.Physics2DRaycaster","UnityEngine.EventSystems.PhysicsRaycaster","UnityEngine.InputSystem.UI.TrackedDeviceRaycaster","UnityEngine.U2D.SpriteShapeController","UnityEngine.U2D.SpriteShapeRenderer","UnityEngine.U2D.PixelPerfectCamera","Spine.Unity.BoneFollowerGraphic","Spine.Unity.SkeletonMecanim","UnityEngine.Animator","Spine.Unity.SkeletonPartsRenderer","Spine.Unity.FollowLocationRigidbody","Spine.Unity.FollowLocationRigidbody2D","Spine.Unity.SkeletonUtility","Spine.Unity.ISkeletonAnimation","Spine.Unity.SkeletonUtilityConstraint","UnityEngine.Splines.SplineExtrude","TMPro.TextContainer","TMPro.TextMeshPro","TMPro.TextMeshProUGUI","TMPro.TMP_Dropdown","TMPro.TMP_SelectionCaret","TMPro.TMP_SubMesh","TMPro.TMP_SubMeshUI","TMPro.TMP_Text","Unity.VisualScripting.StateMachine"]

Deserializers.unityVersion = "2022.3.62f3";

Deserializers.productName = "Test Playable Ads";

Deserializers.lunaInitializationTime = "05/15/2026 03:20:38";

Deserializers.lunaDaysRunning = "0.1";

Deserializers.lunaVersion = "7.2.0";

Deserializers.lunaSHA = "ea08d29afe2968efcb8d91d5624f033c6485cc68";

Deserializers.creativeName = "cat-arrow";

Deserializers.lunaAppID = "39686";

Deserializers.projectId = "a5fdda039b4a4439b85e51a5816877c8";

Deserializers.packagesInfo = "com.unity.inputsystem: 1.14.2\ncom.unity.textmeshpro: 3.0.7\ncom.unity.ugui: 1.0.0";

Deserializers.externalJsLibraries = "";

Deserializers.androidLink = ( typeof window !== "undefined")&&window.$environment.packageConfig.androidLink?window.$environment.packageConfig.androidLink:'Empty';

Deserializers.iosLink = ( typeof window !== "undefined")&&window.$environment.packageConfig.iosLink?window.$environment.packageConfig.iosLink:'Empty';

Deserializers.base64Enabled = "False";

Deserializers.minifyEnabled = "True";

Deserializers.isForceUncompressed = "False";

Deserializers.isAntiAliasingEnabled = "False";

Deserializers.isRuntimeAnalysisEnabledForCode = "True";

Deserializers.runtimeAnalysisExcludedClassesCount = "2067";

Deserializers.runtimeAnalysisExcludedMethodsCount = "5338";

Deserializers.runtimeAnalysisExcludedModules = "physics3d, mecanim-wasm";

Deserializers.isRuntimeAnalysisEnabledForShaders = "True";

Deserializers.isRealtimeShadowsEnabled = "False";

Deserializers.isLunaCompilerV2Used = "True";

Deserializers.companyName = "DefaultCompany";

Deserializers.buildPlatform = "StandaloneOSX";

Deserializers.applicationIdentifier = "com.DefaultCompany.2DProject";

Deserializers.disableAntiAliasing = true;

Deserializers.graphicsConstraint = 24;

Deserializers.linearColorSpace = true;

Deserializers.buildID = "8142dfab-8d7c-4dac-b839-ce1867ee5d46";

Deserializers.runtimeInitializeOnLoadInfos = [[["UnityEngine","Experimental","Rendering","ScriptableRuntimeReflectionSystemSettings","ScriptingDirtyReflectionSystemInstance"]],[["DG","Tweening","DOTween","RuntimeOnLoad"],["UnityEngine","InputSystem","InputSystem","RunInitialUpdate"],["Unity","VisualScripting","RuntimeVSUsageUtility","RuntimeInitializeOnLoadBeforeSceneLoad"]],[["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"]],[],[["Spine","Unity","AttachmentTools","AtlasUtilities","Init"],["UnityEngine","InputSystem","UI","InputSystemUIInputModule","ResetDefaultActions"],["UnityEngine","InputSystem","InputSystem","RunInitializeInPlayer"]]];

Deserializers.typeNameToIdMap = function(){ var i = 0; return Deserializers.types.reduce( function( res, item ) { res[ item ] = i++; return res; }, {} ) }()

