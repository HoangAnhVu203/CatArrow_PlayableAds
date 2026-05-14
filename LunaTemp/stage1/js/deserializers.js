var Deserializers = {}
Deserializers["UnityEngine.JointSpring"] = function (request, data, root) {
  var i510 = root || request.c( 'UnityEngine.JointSpring' )
  var i511 = data
  i510.spring = i511[0]
  i510.damper = i511[1]
  i510.targetPosition = i511[2]
  return i510
}

Deserializers["UnityEngine.JointMotor"] = function (request, data, root) {
  var i512 = root || request.c( 'UnityEngine.JointMotor' )
  var i513 = data
  i512.m_TargetVelocity = i513[0]
  i512.m_Force = i513[1]
  i512.m_FreeSpin = i513[2]
  return i512
}

Deserializers["UnityEngine.JointLimits"] = function (request, data, root) {
  var i514 = root || request.c( 'UnityEngine.JointLimits' )
  var i515 = data
  i514.m_Min = i515[0]
  i514.m_Max = i515[1]
  i514.m_Bounciness = i515[2]
  i514.m_BounceMinVelocity = i515[3]
  i514.m_ContactDistance = i515[4]
  i514.minBounce = i515[5]
  i514.maxBounce = i515[6]
  return i514
}

Deserializers["UnityEngine.JointDrive"] = function (request, data, root) {
  var i516 = root || request.c( 'UnityEngine.JointDrive' )
  var i517 = data
  i516.m_PositionSpring = i517[0]
  i516.m_PositionDamper = i517[1]
  i516.m_MaximumForce = i517[2]
  i516.m_UseAcceleration = i517[3]
  return i516
}

Deserializers["UnityEngine.SoftJointLimitSpring"] = function (request, data, root) {
  var i518 = root || request.c( 'UnityEngine.SoftJointLimitSpring' )
  var i519 = data
  i518.m_Spring = i519[0]
  i518.m_Damper = i519[1]
  return i518
}

Deserializers["UnityEngine.SoftJointLimit"] = function (request, data, root) {
  var i520 = root || request.c( 'UnityEngine.SoftJointLimit' )
  var i521 = data
  i520.m_Limit = i521[0]
  i520.m_Bounciness = i521[1]
  i520.m_ContactDistance = i521[2]
  return i520
}

Deserializers["UnityEngine.WheelFrictionCurve"] = function (request, data, root) {
  var i522 = root || request.c( 'UnityEngine.WheelFrictionCurve' )
  var i523 = data
  i522.m_ExtremumSlip = i523[0]
  i522.m_ExtremumValue = i523[1]
  i522.m_AsymptoteSlip = i523[2]
  i522.m_AsymptoteValue = i523[3]
  i522.m_Stiffness = i523[4]
  return i522
}

Deserializers["UnityEngine.JointAngleLimits2D"] = function (request, data, root) {
  var i524 = root || request.c( 'UnityEngine.JointAngleLimits2D' )
  var i525 = data
  i524.m_LowerAngle = i525[0]
  i524.m_UpperAngle = i525[1]
  return i524
}

Deserializers["UnityEngine.JointMotor2D"] = function (request, data, root) {
  var i526 = root || request.c( 'UnityEngine.JointMotor2D' )
  var i527 = data
  i526.m_MotorSpeed = i527[0]
  i526.m_MaximumMotorTorque = i527[1]
  return i526
}

Deserializers["UnityEngine.JointSuspension2D"] = function (request, data, root) {
  var i528 = root || request.c( 'UnityEngine.JointSuspension2D' )
  var i529 = data
  i528.m_DampingRatio = i529[0]
  i528.m_Frequency = i529[1]
  i528.m_Angle = i529[2]
  return i528
}

Deserializers["UnityEngine.JointTranslationLimits2D"] = function (request, data, root) {
  var i530 = root || request.c( 'UnityEngine.JointTranslationLimits2D' )
  var i531 = data
  i530.m_LowerTranslation = i531[0]
  i530.m_UpperTranslation = i531[1]
  return i530
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Texture2D"] = function (request, data, root) {
  var i532 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Texture2D' )
  var i533 = data
  i532.name = i533[0]
  i532.width = i533[1]
  i532.height = i533[2]
  i532.mipmapCount = i533[3]
  i532.anisoLevel = i533[4]
  i532.filterMode = i533[5]
  i532.hdr = !!i533[6]
  i532.format = i533[7]
  i532.wrapMode = i533[8]
  i532.alphaIsTransparency = !!i533[9]
  i532.alphaSource = i533[10]
  i532.graphicsFormat = i533[11]
  i532.sRGBTexture = !!i533[12]
  i532.desiredColorSpace = i533[13]
  i532.wrapU = i533[14]
  i532.wrapV = i533[15]
  return i532
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material"] = function (request, data, root) {
  var i534 = root || new pc.UnityMaterial()
  var i535 = data
  i534.name = i535[0]
  request.r(i535[1], i535[2], 0, i534, 'shader')
  i534.renderQueue = i535[3]
  i534.enableInstancing = !!i535[4]
  var i537 = i535[5]
  var i536 = []
  for(var i = 0; i < i537.length; i += 1) {
    i536.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter', i537[i + 0]) );
  }
  i534.floatParameters = i536
  var i539 = i535[6]
  var i538 = []
  for(var i = 0; i < i539.length; i += 1) {
    i538.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter', i539[i + 0]) );
  }
  i534.colorParameters = i538
  var i541 = i535[7]
  var i540 = []
  for(var i = 0; i < i541.length; i += 1) {
    i540.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter', i541[i + 0]) );
  }
  i534.vectorParameters = i540
  var i543 = i535[8]
  var i542 = []
  for(var i = 0; i < i543.length; i += 1) {
    i542.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter', i543[i + 0]) );
  }
  i534.textureParameters = i542
  var i545 = i535[9]
  var i544 = []
  for(var i = 0; i < i545.length; i += 1) {
    i544.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag', i545[i + 0]) );
  }
  i534.materialFlags = i544
  return i534
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter"] = function (request, data, root) {
  var i548 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter' )
  var i549 = data
  i548.name = i549[0]
  i548.value = i549[1]
  return i548
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter"] = function (request, data, root) {
  var i552 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter' )
  var i553 = data
  i552.name = i553[0]
  i552.value = new pc.Color(i553[1], i553[2], i553[3], i553[4])
  return i552
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter"] = function (request, data, root) {
  var i556 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter' )
  var i557 = data
  i556.name = i557[0]
  i556.value = new pc.Vec4( i557[1], i557[2], i557[3], i557[4] )
  return i556
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter"] = function (request, data, root) {
  var i560 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter' )
  var i561 = data
  i560.name = i561[0]
  request.r(i561[1], i561[2], 0, i560, 'value')
  return i560
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag"] = function (request, data, root) {
  var i564 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag' )
  var i565 = data
  i564.name = i565[0]
  i564.enabled = !!i565[1]
  return i564
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.RectTransform"] = function (request, data, root) {
  var i566 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.RectTransform' )
  var i567 = data
  i566.pivot = new pc.Vec2( i567[0], i567[1] )
  i566.anchorMin = new pc.Vec2( i567[2], i567[3] )
  i566.anchorMax = new pc.Vec2( i567[4], i567[5] )
  i566.sizeDelta = new pc.Vec2( i567[6], i567[7] )
  i566.anchoredPosition3D = new pc.Vec3( i567[8], i567[9], i567[10] )
  i566.rotation = new pc.Quat(i567[11], i567[12], i567[13], i567[14])
  i566.scale = new pc.Vec3( i567[15], i567[16], i567[17] )
  return i566
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer"] = function (request, data, root) {
  var i568 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer' )
  var i569 = data
  i568.cullTransparentMesh = !!i569[0]
  return i568
}

Deserializers["UnityEngine.UI.Image"] = function (request, data, root) {
  var i570 = root || request.c( 'UnityEngine.UI.Image' )
  var i571 = data
  request.r(i571[0], i571[1], 0, i570, 'm_Sprite')
  i570.m_Type = i571[2]
  i570.m_PreserveAspect = !!i571[3]
  i570.m_FillCenter = !!i571[4]
  i570.m_FillMethod = i571[5]
  i570.m_FillAmount = i571[6]
  i570.m_FillClockwise = !!i571[7]
  i570.m_FillOrigin = i571[8]
  i570.m_UseSpriteMesh = !!i571[9]
  i570.m_PixelsPerUnitMultiplier = i571[10]
  request.r(i571[11], i571[12], 0, i570, 'm_Material')
  i570.m_Maskable = !!i571[13]
  i570.m_Color = new pc.Color(i571[14], i571[15], i571[16], i571[17])
  i570.m_RaycastTarget = !!i571[18]
  i570.m_RaycastPadding = new pc.Vec4( i571[19], i571[20], i571[21], i571[22] )
  return i570
}

Deserializers["PanelLock"] = function (request, data, root) {
  var i572 = root || request.c( 'PanelLock' )
  var i573 = data
  i572.isDestroyOnClose = !!i573[0]
  return i572
}

Deserializers["UIPanelSlider"] = function (request, data, root) {
  var i574 = root || request.c( 'UIPanelSlider' )
  var i575 = data
  request.r(i575[0], i575[1], 0, i574, 'rect')
  i574.duration = i575[2]
  return i574
}

Deserializers["UnityEngine.UI.Text"] = function (request, data, root) {
  var i576 = root || request.c( 'UnityEngine.UI.Text' )
  var i577 = data
  i576.m_FontData = request.d('UnityEngine.UI.FontData', i577[0], i576.m_FontData)
  i576.m_Text = i577[1]
  request.r(i577[2], i577[3], 0, i576, 'm_Material')
  i576.m_Maskable = !!i577[4]
  i576.m_Color = new pc.Color(i577[5], i577[6], i577[7], i577[8])
  i576.m_RaycastTarget = !!i577[9]
  i576.m_RaycastPadding = new pc.Vec4( i577[10], i577[11], i577[12], i577[13] )
  return i576
}

Deserializers["UnityEngine.UI.FontData"] = function (request, data, root) {
  var i578 = root || request.c( 'UnityEngine.UI.FontData' )
  var i579 = data
  request.r(i579[0], i579[1], 0, i578, 'm_Font')
  i578.m_FontSize = i579[2]
  i578.m_FontStyle = i579[3]
  i578.m_BestFit = !!i579[4]
  i578.m_MinSize = i579[5]
  i578.m_MaxSize = i579[6]
  i578.m_Alignment = i579[7]
  i578.m_AlignByGeometry = !!i579[8]
  i578.m_RichText = !!i579[9]
  i578.m_HorizontalOverflow = i579[10]
  i578.m_VerticalOverflow = i579[11]
  i578.m_LineSpacing = i579[12]
  return i578
}

Deserializers["UnityEngine.UI.Outline"] = function (request, data, root) {
  var i580 = root || request.c( 'UnityEngine.UI.Outline' )
  var i581 = data
  i580.m_EffectColor = new pc.Color(i581[0], i581[1], i581[2], i581[3])
  i580.m_EffectDistance = new pc.Vec2( i581[4], i581[5] )
  i580.m_UseGraphicAlpha = !!i581[6]
  return i580
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.GameObject"] = function (request, data, root) {
  var i582 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.GameObject' )
  var i583 = data
  i582.name = i583[0]
  i582.tagId = i583[1]
  i582.enabled = !!i583[2]
  i582.isStatic = !!i583[3]
  i582.layer = i583[4]
  return i582
}

Deserializers["PanelHome"] = function (request, data, root) {
  var i584 = root || request.c( 'PanelHome' )
  var i585 = data
  request.r(i585[0], i585[1], 0, i584, 'content')
  request.r(i585[2], i585[3], 0, i584, 'itemPrefab')
  request.r(i585[4], i585[5], 0, i584, 'playButton')
  i584.showNextCount = i585[6]
  i584.isDestroyOnClose = !!i585[7]
  return i584
}

Deserializers["Spine.Unity.SkeletonGraphic"] = function (request, data, root) {
  var i586 = root || request.c( 'Spine.Unity.SkeletonGraphic' )
  var i587 = data
  request.r(i587[0], i587[1], 0, i586, 'skeletonDataAsset')
  i586.initialSkinName = i587[2]
  i586.initialFlipX = !!i587[3]
  i586.initialFlipY = !!i587[4]
  i586.startingAnimation = i587[5]
  i586.startingLoop = !!i587[6]
  i586.timeScale = i587[7]
  i586.freeze = !!i587[8]
  i586.updateWhenInvisible = i587[9]
  i586.unscaledTime = !!i587[10]
  i586.allowMultipleCanvasRenderers = !!i587[11]
  var i589 = i587[12]
  var i588 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.CanvasRenderer')))
  for(var i = 0; i < i589.length; i += 2) {
  request.r(i589[i + 0], i589[i + 1], 1, i588, '')
  }
  i586.canvasRenderers = i588
  i586.enableSeparatorSlots = !!i587[13]
  i586.updateSeparatorPartLocation = !!i587[14]
  var i591 = i587[15]
  var i590 = []
  for(var i = 0; i < i591.length; i += 1) {
    i590.push( i591[i + 0] );
  }
  i586.separatorSlotNames = i590
  var i593 = i587[16]
  var i592 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Transform')))
  for(var i = 0; i < i593.length; i += 2) {
  request.r(i593[i + 0], i593[i + 1], 1, i592, '')
  }
  i586.separatorParts = i592
  i586.meshGenerator = request.d('Spine.Unity.MeshGenerator', i587[17], i586.meshGenerator)
  request.r(i587[18], i587[19], 0, i586, 'm_Material')
  i586.m_Maskable = !!i587[20]
  i586.m_Color = new pc.Color(i587[21], i587[22], i587[23], i587[24])
  i586.m_RaycastTarget = !!i587[25]
  i586.m_RaycastPadding = new pc.Vec4( i587[26], i587[27], i587[28], i587[29] )
  return i586
}

Deserializers["Spine.Unity.MeshGenerator"] = function (request, data, root) {
  var i600 = root || request.c( 'Spine.Unity.MeshGenerator' )
  var i601 = data
  i600.settings = request.d('Spine.Unity.MeshGenerator+Settings', i601[0], i600.settings)
  return i600
}

Deserializers["Spine.Unity.MeshGenerator+Settings"] = function (request, data, root) {
  var i602 = root || request.c( 'Spine.Unity.MeshGenerator+Settings' )
  var i603 = data
  i602.useClipping = !!i603[0]
  i602.zSpacing = i603[1]
  i602.pmaVertexColors = !!i603[2]
  i602.tintBlack = !!i603[3]
  i602.canvasGroupTintBlack = !!i603[4]
  i602.calculateTangents = !!i603[5]
  i602.addNormals = !!i603[6]
  i602.immutableTriangles = !!i603[7]
  return i602
}

Deserializers["UnityEngine.UI.Button"] = function (request, data, root) {
  var i604 = root || request.c( 'UnityEngine.UI.Button' )
  var i605 = data
  i604.m_OnClick = request.d('UnityEngine.UI.Button+ButtonClickedEvent', i605[0], i604.m_OnClick)
  i604.m_Navigation = request.d('UnityEngine.UI.Navigation', i605[1], i604.m_Navigation)
  i604.m_Transition = i605[2]
  i604.m_Colors = request.d('UnityEngine.UI.ColorBlock', i605[3], i604.m_Colors)
  i604.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i605[4], i604.m_SpriteState)
  i604.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i605[5], i604.m_AnimationTriggers)
  i604.m_Interactable = !!i605[6]
  request.r(i605[7], i605[8], 0, i604, 'm_TargetGraphic')
  return i604
}

Deserializers["UnityEngine.UI.Button+ButtonClickedEvent"] = function (request, data, root) {
  var i606 = root || request.c( 'UnityEngine.UI.Button+ButtonClickedEvent' )
  var i607 = data
  i606.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i607[0], i606.m_PersistentCalls)
  return i606
}

Deserializers["UnityEngine.Events.PersistentCallGroup"] = function (request, data, root) {
  var i608 = root || request.c( 'UnityEngine.Events.PersistentCallGroup' )
  var i609 = data
  var i611 = i609[0]
  var i610 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Events.PersistentCall')))
  for(var i = 0; i < i611.length; i += 1) {
    i610.add(request.d('UnityEngine.Events.PersistentCall', i611[i + 0]));
  }
  i608.m_Calls = i610
  return i608
}

Deserializers["UnityEngine.Events.PersistentCall"] = function (request, data, root) {
  var i614 = root || request.c( 'UnityEngine.Events.PersistentCall' )
  var i615 = data
  request.r(i615[0], i615[1], 0, i614, 'm_Target')
  i614.m_TargetAssemblyTypeName = i615[2]
  i614.m_MethodName = i615[3]
  i614.m_Mode = i615[4]
  i614.m_Arguments = request.d('UnityEngine.Events.ArgumentCache', i615[5], i614.m_Arguments)
  i614.m_CallState = i615[6]
  return i614
}

Deserializers["UnityEngine.Events.ArgumentCache"] = function (request, data, root) {
  var i616 = root || request.c( 'UnityEngine.Events.ArgumentCache' )
  var i617 = data
  request.r(i617[0], i617[1], 0, i616, 'm_ObjectArgument')
  i616.m_ObjectArgumentAssemblyTypeName = i617[2]
  i616.m_IntArgument = i617[3]
  i616.m_FloatArgument = i617[4]
  i616.m_StringArgument = i617[5]
  i616.m_BoolArgument = !!i617[6]
  return i616
}

Deserializers["UnityEngine.UI.Navigation"] = function (request, data, root) {
  var i618 = root || request.c( 'UnityEngine.UI.Navigation' )
  var i619 = data
  i618.m_Mode = i619[0]
  i618.m_WrapAround = !!i619[1]
  request.r(i619[2], i619[3], 0, i618, 'm_SelectOnUp')
  request.r(i619[4], i619[5], 0, i618, 'm_SelectOnDown')
  request.r(i619[6], i619[7], 0, i618, 'm_SelectOnLeft')
  request.r(i619[8], i619[9], 0, i618, 'm_SelectOnRight')
  return i618
}

Deserializers["UnityEngine.UI.ColorBlock"] = function (request, data, root) {
  var i620 = root || request.c( 'UnityEngine.UI.ColorBlock' )
  var i621 = data
  i620.m_NormalColor = new pc.Color(i621[0], i621[1], i621[2], i621[3])
  i620.m_HighlightedColor = new pc.Color(i621[4], i621[5], i621[6], i621[7])
  i620.m_PressedColor = new pc.Color(i621[8], i621[9], i621[10], i621[11])
  i620.m_SelectedColor = new pc.Color(i621[12], i621[13], i621[14], i621[15])
  i620.m_DisabledColor = new pc.Color(i621[16], i621[17], i621[18], i621[19])
  i620.m_ColorMultiplier = i621[20]
  i620.m_FadeDuration = i621[21]
  return i620
}

Deserializers["UnityEngine.UI.SpriteState"] = function (request, data, root) {
  var i622 = root || request.c( 'UnityEngine.UI.SpriteState' )
  var i623 = data
  request.r(i623[0], i623[1], 0, i622, 'm_HighlightedSprite')
  request.r(i623[2], i623[3], 0, i622, 'm_PressedSprite')
  request.r(i623[4], i623[5], 0, i622, 'm_SelectedSprite')
  request.r(i623[6], i623[7], 0, i622, 'm_DisabledSprite')
  return i622
}

Deserializers["UnityEngine.UI.AnimationTriggers"] = function (request, data, root) {
  var i624 = root || request.c( 'UnityEngine.UI.AnimationTriggers' )
  var i625 = data
  i624.m_NormalTrigger = i625[0]
  i624.m_HighlightedTrigger = i625[1]
  i624.m_PressedTrigger = i625[2]
  i624.m_SelectedTrigger = i625[3]
  i624.m_DisabledTrigger = i625[4]
  return i624
}

Deserializers["UnityEngine.UI.ScrollRect"] = function (request, data, root) {
  var i626 = root || request.c( 'UnityEngine.UI.ScrollRect' )
  var i627 = data
  request.r(i627[0], i627[1], 0, i626, 'm_Content')
  i626.m_Horizontal = !!i627[2]
  i626.m_Vertical = !!i627[3]
  i626.m_MovementType = i627[4]
  i626.m_Elasticity = i627[5]
  i626.m_Inertia = !!i627[6]
  i626.m_DecelerationRate = i627[7]
  i626.m_ScrollSensitivity = i627[8]
  request.r(i627[9], i627[10], 0, i626, 'm_Viewport')
  request.r(i627[11], i627[12], 0, i626, 'm_HorizontalScrollbar')
  request.r(i627[13], i627[14], 0, i626, 'm_VerticalScrollbar')
  i626.m_HorizontalScrollbarVisibility = i627[15]
  i626.m_VerticalScrollbarVisibility = i627[16]
  i626.m_HorizontalScrollbarSpacing = i627[17]
  i626.m_VerticalScrollbarSpacing = i627[18]
  i626.m_OnValueChanged = request.d('UnityEngine.UI.ScrollRect+ScrollRectEvent', i627[19], i626.m_OnValueChanged)
  return i626
}

Deserializers["UnityEngine.UI.ScrollRect+ScrollRectEvent"] = function (request, data, root) {
  var i628 = root || request.c( 'UnityEngine.UI.ScrollRect+ScrollRectEvent' )
  var i629 = data
  i628.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i629[0], i628.m_PersistentCalls)
  return i628
}

Deserializers["UnityEngine.UI.Mask"] = function (request, data, root) {
  var i630 = root || request.c( 'UnityEngine.UI.Mask' )
  var i631 = data
  i630.m_ShowMaskGraphic = !!i631[0]
  return i630
}

Deserializers["UnityEngine.UI.VerticalLayoutGroup"] = function (request, data, root) {
  var i632 = root || request.c( 'UnityEngine.UI.VerticalLayoutGroup' )
  var i633 = data
  i632.m_Spacing = i633[0]
  i632.m_ChildForceExpandWidth = !!i633[1]
  i632.m_ChildForceExpandHeight = !!i633[2]
  i632.m_ChildControlWidth = !!i633[3]
  i632.m_ChildControlHeight = !!i633[4]
  i632.m_ChildScaleWidth = !!i633[5]
  i632.m_ChildScaleHeight = !!i633[6]
  i632.m_ReverseArrangement = !!i633[7]
  i632.m_Padding = UnityEngine.RectOffset.FromPaddings(i633[8], i633[9], i633[10], i633[11])
  i632.m_ChildAlignment = i633[12]
  return i632
}

Deserializers["UnityEngine.UI.ContentSizeFitter"] = function (request, data, root) {
  var i634 = root || request.c( 'UnityEngine.UI.ContentSizeFitter' )
  var i635 = data
  i634.m_HorizontalFit = i635[0]
  i634.m_VerticalFit = i635[1]
  return i634
}

Deserializers["HomeLevelItemUI"] = function (request, data, root) {
  var i636 = root || request.c( 'HomeLevelItemUI' )
  var i637 = data
  request.r(i637[0], i637[1], 0, i636, 'bubble')
  request.r(i637[2], i637[3], 0, i636, 'levelText')
  request.r(i637[4], i637[5], 0, i636, 'normalSprite')
  request.r(i637[6], i637[7], 0, i636, 'currentSprite')
  i636.normalColor = new pc.Color(i637[8], i637[9], i637[10], i637[11])
  i636.currentColor = new pc.Color(i637[12], i637[13], i637[14], i637[15])
  return i636
}

Deserializers["PanelCalendar"] = function (request, data, root) {
  var i638 = root || request.c( 'PanelCalendar' )
  var i639 = data
  var i641 = i639[0]
  var i640 = []
  for(var i = 0; i < i641.length; i += 2) {
  request.r(i641[i + 0], i641[i + 1], 2, i640, '')
  }
  i638.weeks = i640
  request.r(i639[1], i639[2], 0, i638, 'MonthAndYear')
  i638.currDate = request.d('System.DateTime', i639[3], i638.currDate)
  i638.futureAlpha = i639[4]
  request.r(i639[5], i639[6], 0, i638, 'prevMonthBtn')
  request.r(i639[7], i639[8], 0, i638, 'nextMonthBtn')
  request.r(i639[9], i639[10], 0, i638, 'playBtn')
  request.r(i639[11], i639[12], 0, i638, 'monthPercentText')
  request.r(i639[13], i639[14], 0, i638, 'monthFillImage')
  request.r(i639[15], i639[16], 0, i638, 'monthlyArt')
  request.r(i639[17], i639[18], 0, i638, 'monthBaseImage')
  request.r(i639[19], i639[20], 0, i638, 'monthArtImage')
  request.r(i639[21], i639[22], 0, i638, 'lockObjectAtLevel20')
  i638.lockAtLevel = i639[23]
  i638.isDestroyOnClose = !!i639[24]
  return i638
}

Deserializers["System.DateTime"] = function (request, data, root) {
  var i644 = root || request.c( 'System.DateTime' )
  var i645 = data
  return i644
}

Deserializers["UnityEngine.UI.HorizontalLayoutGroup"] = function (request, data, root) {
  var i646 = root || request.c( 'UnityEngine.UI.HorizontalLayoutGroup' )
  var i647 = data
  i646.m_Spacing = i647[0]
  i646.m_ChildForceExpandWidth = !!i647[1]
  i646.m_ChildForceExpandHeight = !!i647[2]
  i646.m_ChildControlWidth = !!i647[3]
  i646.m_ChildControlHeight = !!i647[4]
  i646.m_ChildScaleWidth = !!i647[5]
  i646.m_ChildScaleHeight = !!i647[6]
  i646.m_ReverseArrangement = !!i647[7]
  i646.m_Padding = UnityEngine.RectOffset.FromPaddings(i647[8], i647[9], i647[10], i647[11])
  i646.m_ChildAlignment = i647[12]
  return i646
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Transform"] = function (request, data, root) {
  var i648 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Transform' )
  var i649 = data
  i648.position = new pc.Vec3( i649[0], i649[1], i649[2] )
  i648.scale = new pc.Vec3( i649[3], i649[4], i649[5] )
  i648.rotation = new pc.Quat(i649[6], i649[7], i649[8], i649[9])
  return i648
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshFilter"] = function (request, data, root) {
  var i650 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshFilter' )
  var i651 = data
  request.r(i651[0], i651[1], 0, i650, 'sharedMesh')
  return i650
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshRenderer"] = function (request, data, root) {
  var i652 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshRenderer' )
  var i653 = data
  request.r(i653[0], i653[1], 0, i652, 'additionalVertexStreams')
  i652.enabled = !!i653[2]
  request.r(i653[3], i653[4], 0, i652, 'sharedMaterial')
  var i655 = i653[5]
  var i654 = []
  for(var i = 0; i < i655.length; i += 2) {
  request.r(i655[i + 0], i655[i + 1], 2, i654, '')
  }
  i652.sharedMaterials = i654
  i652.receiveShadows = !!i653[6]
  i652.shadowCastingMode = i653[7]
  i652.sortingLayerID = i653[8]
  i652.sortingOrder = i653[9]
  i652.lightmapIndex = i653[10]
  i652.lightmapSceneIndex = i653[11]
  i652.lightmapScaleOffset = new pc.Vec4( i653[12], i653[13], i653[14], i653[15] )
  i652.lightProbeUsage = i653[16]
  i652.reflectionProbeUsage = i653[17]
  return i652
}

Deserializers["Spine.Unity.SkeletonAnimation"] = function (request, data, root) {
  var i658 = root || request.c( 'Spine.Unity.SkeletonAnimation' )
  var i659 = data
  i658.loop = !!i659[0]
  i658.timeScale = i659[1]
  request.r(i659[2], i659[3], 0, i658, 'skeletonDataAsset')
  i658.initialSkinName = i659[4]
  i658.initialFlipX = !!i659[5]
  i658.initialFlipY = !!i659[6]
  i658.updateWhenInvisible = i659[7]
  i658.zSpacing = i659[8]
  i658.useClipping = !!i659[9]
  i658.immutableTriangles = !!i659[10]
  i658.pmaVertexColors = !!i659[11]
  i658.clearStateOnDisable = !!i659[12]
  i658.tintBlack = !!i659[13]
  i658.singleSubmesh = !!i659[14]
  i658.fixDrawOrder = !!i659[15]
  i658.addNormals = !!i659[16]
  i658.calculateTangents = !!i659[17]
  i658.maskInteraction = i659[18]
  i658.maskMaterials = request.d('Spine.Unity.SkeletonRenderer+SpriteMaskInteractionMaterials', i659[19], i658.maskMaterials)
  i658.disableRenderingOnOverride = !!i659[20]
  i658._animationName = i659[21]
  var i661 = i659[22]
  var i660 = []
  for(var i = 0; i < i661.length; i += 1) {
    i660.push( i661[i + 0] );
  }
  i658.separatorSlotNames = i660
  return i658
}

Deserializers["Spine.Unity.SkeletonRenderer+SpriteMaskInteractionMaterials"] = function (request, data, root) {
  var i662 = root || request.c( 'Spine.Unity.SkeletonRenderer+SpriteMaskInteractionMaterials' )
  var i663 = data
  var i665 = i663[0]
  var i664 = []
  for(var i = 0; i < i665.length; i += 2) {
  request.r(i665[i + 0], i665[i + 1], 2, i664, '')
  }
  i662.materialsMaskDisabled = i664
  var i667 = i663[1]
  var i666 = []
  for(var i = 0; i < i667.length; i += 2) {
  request.r(i667[i + 0], i667[i + 1], 2, i666, '')
  }
  i662.materialsInsideMask = i666
  var i669 = i663[2]
  var i668 = []
  for(var i = 0; i < i669.length; i += 2) {
  request.r(i669[i + 0], i669[i + 1], 2, i668, '')
  }
  i662.materialsOutsideMask = i668
  return i662
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh"] = function (request, data, root) {
  var i670 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh' )
  var i671 = data
  i670.name = i671[0]
  i670.halfPrecision = !!i671[1]
  i670.useSimplification = !!i671[2]
  i670.useUInt32IndexFormat = !!i671[3]
  i670.vertexCount = i671[4]
  i670.aabb = i671[5]
  var i673 = i671[6]
  var i672 = []
  for(var i = 0; i < i673.length; i += 1) {
    i672.push( !!i673[i + 0] );
  }
  i670.streams = i672
  i670.vertices = i671[7]
  var i675 = i671[8]
  var i674 = []
  for(var i = 0; i < i675.length; i += 1) {
    i674.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh', i675[i + 0]) );
  }
  i670.subMeshes = i674
  var i677 = i671[9]
  var i676 = []
  for(var i = 0; i < i677.length; i += 16) {
    i676.push( new pc.Mat4().setData(i677[i + 0], i677[i + 1], i677[i + 2], i677[i + 3],  i677[i + 4], i677[i + 5], i677[i + 6], i677[i + 7],  i677[i + 8], i677[i + 9], i677[i + 10], i677[i + 11],  i677[i + 12], i677[i + 13], i677[i + 14], i677[i + 15]) );
  }
  i670.bindposes = i676
  var i679 = i671[10]
  var i678 = []
  for(var i = 0; i < i679.length; i += 1) {
    i678.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape', i679[i + 0]) );
  }
  i670.blendShapes = i678
  return i670
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh"] = function (request, data, root) {
  var i684 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh' )
  var i685 = data
  i684.triangles = i685[0]
  return i684
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape"] = function (request, data, root) {
  var i690 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape' )
  var i691 = data
  i690.name = i691[0]
  var i693 = i691[1]
  var i692 = []
  for(var i = 0; i < i693.length; i += 1) {
    i692.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame', i693[i + 0]) );
  }
  i690.frames = i692
  return i690
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.Scene"] = function (request, data, root) {
  var i694 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.Scene' )
  var i695 = data
  i694.name = i695[0]
  i694.index = i695[1]
  i694.startup = !!i695[2]
  return i694
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Camera"] = function (request, data, root) {
  var i696 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Camera' )
  var i697 = data
  i696.aspect = i697[0]
  i696.orthographic = !!i697[1]
  i696.orthographicSize = i697[2]
  i696.backgroundColor = new pc.Color(i697[3], i697[4], i697[5], i697[6])
  i696.nearClipPlane = i697[7]
  i696.farClipPlane = i697[8]
  i696.fieldOfView = i697[9]
  i696.depth = i697[10]
  i696.clearFlags = i697[11]
  i696.cullingMask = i697[12]
  i696.rect = i697[13]
  request.r(i697[14], i697[15], 0, i696, 'targetTexture')
  i696.usePhysicalProperties = !!i697[16]
  i696.focalLength = i697[17]
  i696.sensorSize = new pc.Vec2( i697[18], i697[19] )
  i696.lensShift = new pc.Vec2( i697[20], i697[21] )
  i696.gateFit = i697[22]
  i696.commandBufferCount = i697[23]
  i696.cameraType = i697[24]
  i696.enabled = !!i697[25]
  return i696
}

Deserializers["CameraZoomController"] = function (request, data, root) {
  var i698 = root || request.c( 'CameraZoomController' )
  var i699 = data
  request.r(i699[0], i699[1], 0, i698, 'cam')
  i698.paddingWorld = i699[2]
  i698.gameplaySize = i699[3]
  i698.overviewMin = i699[4]
  i698.overviewMax = i699[5]
  i698.duration = i699[6]
  i698.ease = new pc.AnimationCurve( { keys_flow: i699[7] } )
  i698.captureOriginOnFirstUse = !!i699[8]
  i698.returnDelay = i699[9]
  i698.returnDuration = i699[10]
  i698.returnEase = new pc.AnimationCurve( { keys_flow: i699[11] } )
  return i698
}

Deserializers["BoardPanController"] = function (request, data, root) {
  var i700 = root || request.c( 'BoardPanController' )
  var i701 = data
  i700.enablePan = !!i701[0]
  i700.maxOffset = new pc.Vec2( i701[1], i701[2] )
  i700.follow = i701[3]
  i700.inertia = i701[4]
  request.r(i701[5], i701[6], 0, i700, 'cam')
  i700.dragStartThresholdPx = i701[7]
  i700.blockPanMask = UnityEngine.LayerMask.FromIntegerValue( i701[8] )
  i700.enableZoom = !!i701[9]
  i700.zoomSpeedMouse = i701[10]
  i700.zoomSpeedPinch = i701[11]
  i700.zoomLerp = i701[12]
  i700.fitMargin = i701[13]
  i700.maxZoomInMultiplier = i701[14]
  return i700
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystem"] = function (request, data, root) {
  var i702 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystem' )
  var i703 = data
  i702.main = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule', i703[0], i702.main)
  i702.colorBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule', i703[1], i702.colorBySpeed)
  i702.colorOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule', i703[2], i702.colorOverLifetime)
  i702.emission = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule', i703[3], i702.emission)
  i702.rotationBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule', i703[4], i702.rotationBySpeed)
  i702.rotationOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule', i703[5], i702.rotationOverLifetime)
  i702.shape = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule', i703[6], i702.shape)
  i702.sizeBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule', i703[7], i702.sizeBySpeed)
  i702.sizeOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule', i703[8], i702.sizeOverLifetime)
  i702.textureSheetAnimation = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule', i703[9], i702.textureSheetAnimation)
  i702.velocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule', i703[10], i702.velocityOverLifetime)
  i702.noise = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule', i703[11], i702.noise)
  i702.inheritVelocity = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule', i703[12], i702.inheritVelocity)
  i702.forceOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule', i703[13], i702.forceOverLifetime)
  i702.limitVelocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule', i703[14], i702.limitVelocityOverLifetime)
  i702.useAutoRandomSeed = !!i703[15]
  i702.randomSeed = i703[16]
  return i702
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule"] = function (request, data, root) {
  var i704 = root || new pc.ParticleSystemMain()
  var i705 = data
  i704.duration = i705[0]
  i704.loop = !!i705[1]
  i704.prewarm = !!i705[2]
  i704.startDelay = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i705[3], i704.startDelay)
  i704.startLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i705[4], i704.startLifetime)
  i704.startSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i705[5], i704.startSpeed)
  i704.startSize3D = !!i705[6]
  i704.startSizeX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i705[7], i704.startSizeX)
  i704.startSizeY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i705[8], i704.startSizeY)
  i704.startSizeZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i705[9], i704.startSizeZ)
  i704.startRotation3D = !!i705[10]
  i704.startRotationX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i705[11], i704.startRotationX)
  i704.startRotationY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i705[12], i704.startRotationY)
  i704.startRotationZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i705[13], i704.startRotationZ)
  i704.startColor = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i705[14], i704.startColor)
  i704.gravityModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i705[15], i704.gravityModifier)
  i704.simulationSpace = i705[16]
  request.r(i705[17], i705[18], 0, i704, 'customSimulationSpace')
  i704.simulationSpeed = i705[19]
  i704.useUnscaledTime = !!i705[20]
  i704.scalingMode = i705[21]
  i704.playOnAwake = !!i705[22]
  i704.maxParticles = i705[23]
  i704.emitterVelocityMode = i705[24]
  i704.stopAction = i705[25]
  return i704
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve"] = function (request, data, root) {
  var i706 = root || new pc.MinMaxCurve()
  var i707 = data
  i706.mode = i707[0]
  i706.curveMin = new pc.AnimationCurve( { keys_flow: i707[1] } )
  i706.curveMax = new pc.AnimationCurve( { keys_flow: i707[2] } )
  i706.curveMultiplier = i707[3]
  i706.constantMin = i707[4]
  i706.constantMax = i707[5]
  return i706
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient"] = function (request, data, root) {
  var i708 = root || new pc.MinMaxGradient()
  var i709 = data
  i708.mode = i709[0]
  i708.gradientMin = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i709[1], i708.gradientMin)
  i708.gradientMax = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i709[2], i708.gradientMax)
  i708.colorMin = new pc.Color(i709[3], i709[4], i709[5], i709[6])
  i708.colorMax = new pc.Color(i709[7], i709[8], i709[9], i709[10])
  return i708
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient"] = function (request, data, root) {
  var i710 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient' )
  var i711 = data
  i710.mode = i711[0]
  var i713 = i711[1]
  var i712 = []
  for(var i = 0; i < i713.length; i += 1) {
    i712.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey', i713[i + 0]) );
  }
  i710.colorKeys = i712
  var i715 = i711[2]
  var i714 = []
  for(var i = 0; i < i715.length; i += 1) {
    i714.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey', i715[i + 0]) );
  }
  i710.alphaKeys = i714
  return i710
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey"] = function (request, data, root) {
  var i718 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey' )
  var i719 = data
  i718.color = new pc.Color(i719[0], i719[1], i719[2], i719[3])
  i718.time = i719[4]
  return i718
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey"] = function (request, data, root) {
  var i722 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey' )
  var i723 = data
  i722.alpha = i723[0]
  i722.time = i723[1]
  return i722
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule"] = function (request, data, root) {
  var i724 = root || new pc.ParticleSystemColorBySpeed()
  var i725 = data
  i724.enabled = !!i725[0]
  i724.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i725[1], i724.color)
  i724.range = new pc.Vec2( i725[2], i725[3] )
  return i724
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule"] = function (request, data, root) {
  var i726 = root || new pc.ParticleSystemColorOverLifetime()
  var i727 = data
  i726.enabled = !!i727[0]
  i726.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i727[1], i726.color)
  return i726
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule"] = function (request, data, root) {
  var i728 = root || new pc.ParticleSystemEmitter()
  var i729 = data
  i728.enabled = !!i729[0]
  i728.rateOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i729[1], i728.rateOverTime)
  i728.rateOverDistance = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i729[2], i728.rateOverDistance)
  var i731 = i729[3]
  var i730 = []
  for(var i = 0; i < i731.length; i += 1) {
    i730.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst', i731[i + 0]) );
  }
  i728.bursts = i730
  return i728
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst"] = function (request, data, root) {
  var i734 = root || new pc.ParticleSystemBurst()
  var i735 = data
  i734.count = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i735[0], i734.count)
  i734.cycleCount = i735[1]
  i734.minCount = i735[2]
  i734.maxCount = i735[3]
  i734.repeatInterval = i735[4]
  i734.time = i735[5]
  return i734
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule"] = function (request, data, root) {
  var i736 = root || new pc.ParticleSystemRotationBySpeed()
  var i737 = data
  i736.enabled = !!i737[0]
  i736.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i737[1], i736.x)
  i736.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i737[2], i736.y)
  i736.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i737[3], i736.z)
  i736.separateAxes = !!i737[4]
  i736.range = new pc.Vec2( i737[5], i737[6] )
  return i736
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule"] = function (request, data, root) {
  var i738 = root || new pc.ParticleSystemRotationOverLifetime()
  var i739 = data
  i738.enabled = !!i739[0]
  i738.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i739[1], i738.x)
  i738.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i739[2], i738.y)
  i738.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i739[3], i738.z)
  i738.separateAxes = !!i739[4]
  return i738
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule"] = function (request, data, root) {
  var i740 = root || new pc.ParticleSystemShape()
  var i741 = data
  i740.enabled = !!i741[0]
  i740.shapeType = i741[1]
  i740.randomDirectionAmount = i741[2]
  i740.sphericalDirectionAmount = i741[3]
  i740.randomPositionAmount = i741[4]
  i740.alignToDirection = !!i741[5]
  i740.radius = i741[6]
  i740.radiusMode = i741[7]
  i740.radiusSpread = i741[8]
  i740.radiusSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i741[9], i740.radiusSpeed)
  i740.radiusThickness = i741[10]
  i740.angle = i741[11]
  i740.length = i741[12]
  i740.boxThickness = new pc.Vec3( i741[13], i741[14], i741[15] )
  i740.meshShapeType = i741[16]
  request.r(i741[17], i741[18], 0, i740, 'mesh')
  request.r(i741[19], i741[20], 0, i740, 'meshRenderer')
  request.r(i741[21], i741[22], 0, i740, 'skinnedMeshRenderer')
  i740.useMeshMaterialIndex = !!i741[23]
  i740.meshMaterialIndex = i741[24]
  i740.useMeshColors = !!i741[25]
  i740.normalOffset = i741[26]
  i740.arc = i741[27]
  i740.arcMode = i741[28]
  i740.arcSpread = i741[29]
  i740.arcSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i741[30], i740.arcSpeed)
  i740.donutRadius = i741[31]
  i740.position = new pc.Vec3( i741[32], i741[33], i741[34] )
  i740.rotation = new pc.Vec3( i741[35], i741[36], i741[37] )
  i740.scale = new pc.Vec3( i741[38], i741[39], i741[40] )
  return i740
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule"] = function (request, data, root) {
  var i742 = root || new pc.ParticleSystemSizeBySpeed()
  var i743 = data
  i742.enabled = !!i743[0]
  i742.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i743[1], i742.x)
  i742.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i743[2], i742.y)
  i742.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i743[3], i742.z)
  i742.separateAxes = !!i743[4]
  i742.range = new pc.Vec2( i743[5], i743[6] )
  return i742
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule"] = function (request, data, root) {
  var i744 = root || new pc.ParticleSystemSizeOverLifetime()
  var i745 = data
  i744.enabled = !!i745[0]
  i744.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i745[1], i744.x)
  i744.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i745[2], i744.y)
  i744.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i745[3], i744.z)
  i744.separateAxes = !!i745[4]
  return i744
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule"] = function (request, data, root) {
  var i746 = root || new pc.ParticleSystemTextureSheetAnimation()
  var i747 = data
  i746.enabled = !!i747[0]
  i746.mode = i747[1]
  i746.animation = i747[2]
  i746.numTilesX = i747[3]
  i746.numTilesY = i747[4]
  i746.useRandomRow = !!i747[5]
  i746.frameOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i747[6], i746.frameOverTime)
  i746.startFrame = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i747[7], i746.startFrame)
  i746.cycleCount = i747[8]
  i746.rowIndex = i747[9]
  i746.flipU = i747[10]
  i746.flipV = i747[11]
  i746.spriteCount = i747[12]
  var i749 = i747[13]
  var i748 = []
  for(var i = 0; i < i749.length; i += 2) {
  request.r(i749[i + 0], i749[i + 1], 2, i748, '')
  }
  i746.sprites = i748
  return i746
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule"] = function (request, data, root) {
  var i752 = root || new pc.ParticleSystemVelocityOverLifetime()
  var i753 = data
  i752.enabled = !!i753[0]
  i752.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i753[1], i752.x)
  i752.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i753[2], i752.y)
  i752.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i753[3], i752.z)
  i752.radial = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i753[4], i752.radial)
  i752.speedModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i753[5], i752.speedModifier)
  i752.space = i753[6]
  i752.orbitalX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i753[7], i752.orbitalX)
  i752.orbitalY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i753[8], i752.orbitalY)
  i752.orbitalZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i753[9], i752.orbitalZ)
  i752.orbitalOffsetX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i753[10], i752.orbitalOffsetX)
  i752.orbitalOffsetY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i753[11], i752.orbitalOffsetY)
  i752.orbitalOffsetZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i753[12], i752.orbitalOffsetZ)
  return i752
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule"] = function (request, data, root) {
  var i754 = root || new pc.ParticleSystemNoise()
  var i755 = data
  i754.enabled = !!i755[0]
  i754.separateAxes = !!i755[1]
  i754.strengthX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i755[2], i754.strengthX)
  i754.strengthY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i755[3], i754.strengthY)
  i754.strengthZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i755[4], i754.strengthZ)
  i754.frequency = i755[5]
  i754.damping = !!i755[6]
  i754.octaveCount = i755[7]
  i754.octaveMultiplier = i755[8]
  i754.octaveScale = i755[9]
  i754.quality = i755[10]
  i754.scrollSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i755[11], i754.scrollSpeed)
  i754.scrollSpeedMultiplier = i755[12]
  i754.remapEnabled = !!i755[13]
  i754.remapX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i755[14], i754.remapX)
  i754.remapY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i755[15], i754.remapY)
  i754.remapZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i755[16], i754.remapZ)
  i754.positionAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i755[17], i754.positionAmount)
  i754.rotationAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i755[18], i754.rotationAmount)
  i754.sizeAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i755[19], i754.sizeAmount)
  return i754
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule"] = function (request, data, root) {
  var i756 = root || new pc.ParticleSystemInheritVelocity()
  var i757 = data
  i756.enabled = !!i757[0]
  i756.mode = i757[1]
  i756.curve = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i757[2], i756.curve)
  return i756
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule"] = function (request, data, root) {
  var i758 = root || new pc.ParticleSystemForceOverLifetime()
  var i759 = data
  i758.enabled = !!i759[0]
  i758.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i759[1], i758.x)
  i758.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i759[2], i758.y)
  i758.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i759[3], i758.z)
  i758.space = i759[4]
  i758.randomized = !!i759[5]
  return i758
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule"] = function (request, data, root) {
  var i760 = root || new pc.ParticleSystemLimitVelocityOverLifetime()
  var i761 = data
  i760.enabled = !!i761[0]
  i760.limit = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i761[1], i760.limit)
  i760.limitX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i761[2], i760.limitX)
  i760.limitY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i761[3], i760.limitY)
  i760.limitZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i761[4], i760.limitZ)
  i760.dampen = i761[5]
  i760.separateAxes = !!i761[6]
  i760.space = i761[7]
  i760.drag = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i761[8], i760.drag)
  i760.multiplyDragByParticleSize = !!i761[9]
  i760.multiplyDragByParticleVelocity = !!i761[10]
  return i760
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer"] = function (request, data, root) {
  var i762 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer' )
  var i763 = data
  request.r(i763[0], i763[1], 0, i762, 'mesh')
  i762.meshCount = i763[2]
  i762.activeVertexStreamsCount = i763[3]
  i762.alignment = i763[4]
  i762.renderMode = i763[5]
  i762.sortMode = i763[6]
  i762.lengthScale = i763[7]
  i762.velocityScale = i763[8]
  i762.cameraVelocityScale = i763[9]
  i762.normalDirection = i763[10]
  i762.sortingFudge = i763[11]
  i762.minParticleSize = i763[12]
  i762.maxParticleSize = i763[13]
  i762.pivot = new pc.Vec3( i763[14], i763[15], i763[16] )
  request.r(i763[17], i763[18], 0, i762, 'trailMaterial')
  i762.applyActiveColorSpace = !!i763[19]
  i762.enabled = !!i763[20]
  request.r(i763[21], i763[22], 0, i762, 'sharedMaterial')
  var i765 = i763[23]
  var i764 = []
  for(var i = 0; i < i765.length; i += 2) {
  request.r(i765[i + 0], i765[i + 1], 2, i764, '')
  }
  i762.sharedMaterials = i764
  i762.receiveShadows = !!i763[24]
  i762.shadowCastingMode = i763[25]
  i762.sortingLayerID = i763[26]
  i762.sortingOrder = i763[27]
  i762.lightmapIndex = i763[28]
  i762.lightmapSceneIndex = i763[29]
  i762.lightmapScaleOffset = new pc.Vec4( i763[30], i763[31], i763[32], i763[33] )
  i762.lightProbeUsage = i763[34]
  i762.reflectionProbeUsage = i763[35]
  return i762
}

Deserializers["UnityEngine.EventSystems.EventSystem"] = function (request, data, root) {
  var i766 = root || request.c( 'UnityEngine.EventSystems.EventSystem' )
  var i767 = data
  request.r(i767[0], i767[1], 0, i766, 'm_FirstSelected')
  i766.m_sendNavigationEvents = !!i767[2]
  i766.m_DragThreshold = i767[3]
  return i766
}

Deserializers["UnityEngine.InputSystem.UI.InputSystemUIInputModule"] = function (request, data, root) {
  var i768 = root || request.c( 'UnityEngine.InputSystem.UI.InputSystemUIInputModule' )
  var i769 = data
  i768.m_MoveRepeatDelay = i769[0]
  i768.m_MoveRepeatRate = i769[1]
  request.r(i769[2], i769[3], 0, i768, 'm_XRTrackingOrigin')
  request.r(i769[4], i769[5], 0, i768, 'm_ActionsAsset')
  request.r(i769[6], i769[7], 0, i768, 'm_PointAction')
  request.r(i769[8], i769[9], 0, i768, 'm_MoveAction')
  request.r(i769[10], i769[11], 0, i768, 'm_SubmitAction')
  request.r(i769[12], i769[13], 0, i768, 'm_CancelAction')
  request.r(i769[14], i769[15], 0, i768, 'm_LeftClickAction')
  request.r(i769[16], i769[17], 0, i768, 'm_MiddleClickAction')
  request.r(i769[18], i769[19], 0, i768, 'm_RightClickAction')
  request.r(i769[20], i769[21], 0, i768, 'm_ScrollWheelAction')
  request.r(i769[22], i769[23], 0, i768, 'm_TrackedDevicePositionAction')
  request.r(i769[24], i769[25], 0, i768, 'm_TrackedDeviceOrientationAction')
  i768.m_DeselectOnBackgroundClick = !!i769[26]
  i768.m_PointerBehavior = i769[27]
  i768.m_CursorLockBehavior = i769[28]
  i768.m_ScrollDeltaPerTick = i769[29]
  i768.m_SendPointerHoverToParent = !!i769[30]
  return i768
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Canvas"] = function (request, data, root) {
  var i770 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Canvas' )
  var i771 = data
  i770.planeDistance = i771[0]
  i770.referencePixelsPerUnit = i771[1]
  i770.isFallbackOverlay = !!i771[2]
  i770.renderMode = i771[3]
  i770.renderOrder = i771[4]
  i770.sortingLayerName = i771[5]
  i770.sortingOrder = i771[6]
  i770.scaleFactor = i771[7]
  request.r(i771[8], i771[9], 0, i770, 'worldCamera')
  i770.overrideSorting = !!i771[10]
  i770.pixelPerfect = !!i771[11]
  i770.targetDisplay = i771[12]
  i770.overridePixelPerfect = !!i771[13]
  i770.enabled = !!i771[14]
  return i770
}

Deserializers["UnityEngine.UI.CanvasScaler"] = function (request, data, root) {
  var i772 = root || request.c( 'UnityEngine.UI.CanvasScaler' )
  var i773 = data
  i772.m_UiScaleMode = i773[0]
  i772.m_ReferencePixelsPerUnit = i773[1]
  i772.m_ScaleFactor = i773[2]
  i772.m_ReferenceResolution = new pc.Vec2( i773[3], i773[4] )
  i772.m_ScreenMatchMode = i773[5]
  i772.m_MatchWidthOrHeight = i773[6]
  i772.m_PhysicalUnit = i773[7]
  i772.m_FallbackScreenDPI = i773[8]
  i772.m_DefaultSpriteDPI = i773[9]
  i772.m_DynamicPixelsPerUnit = i773[10]
  i772.m_PresetInfoIsWorld = !!i773[11]
  return i772
}

Deserializers["UnityEngine.UI.GraphicRaycaster"] = function (request, data, root) {
  var i774 = root || request.c( 'UnityEngine.UI.GraphicRaycaster' )
  var i775 = data
  i774.m_IgnoreReversedGraphics = !!i775[0]
  i774.m_BlockingObjects = i775[1]
  i774.m_BlockingMask = UnityEngine.LayerMask.FromIntegerValue( i775[2] )
  return i774
}

Deserializers["UIManager"] = function (request, data, root) {
  var i776 = root || request.c( 'UIManager' )
  var i777 = data
  request.r(i777[0], i777[1], 0, i776, 'parent')
  return i776
}

Deserializers["TabTransitionController"] = function (request, data, root) {
  var i778 = root || request.c( 'TabTransitionController' )
  var i779 = data
  request.r(i779[0], i779[1], 0, i778, 'panelContainer')
  request.r(i779[2], i779[3], 0, i778, 'lockPanelGO')
  request.r(i779[4], i779[5], 0, i778, 'homePanelGO')
  request.r(i779[6], i779[7], 0, i778, 'calendarPanelGO')
  request.r(i779[8], i779[9], 0, i778, 'lockSlider')
  request.r(i779[10], i779[11], 0, i778, 'homeSlider')
  request.r(i779[12], i779[13], 0, i778, 'calendarSlider')
  i778.startTab = i779[14]
  return i778
}

Deserializers["GameManagerTemp"] = function (request, data, root) {
  var i780 = root || request.c( 'GameManagerTemp' )
  var i781 = data
  request.r(i781[0], i781[1], 0, i780, 'particle1')
  request.r(i781[2], i781[3], 0, i780, 'particle2')
  request.r(i781[4], i781[5], 0, i780, 'particle3')
  i780.delayBetweenParticles = i781[6]
  return i780
}

Deserializers["UIBoot"] = function (request, data, root) {
  var i782 = root || request.c( 'UIBoot' )
  var i783 = data
  return i782
}

Deserializers["Level_0"] = function (request, data, root) {
  var i784 = root || request.c( 'Level_0' )
  var i785 = data
  request.r(i785[0], i785[1], 0, i784, 'targetA')
  request.r(i785[2], i785[3], 0, i784, 'targetB')
  request.r(i785[4], i785[5], 0, i784, 'targetC')
  i784.lineLayer = UnityEngine.LayerMask.FromIntegerValue( i785[6] )
  return i784
}

Deserializers["GridManager"] = function (request, data, root) {
  var i786 = root || request.c( 'GridManager' )
  var i787 = data
  i786.width = i787[0]
  i786.height = i787[1]
  i786.cellSize = i787[2]
  i786.origin = new pc.Vec2( i787[3], i787[4] )
  i786.drawGizmos = !!i787[5]
  i786.drawRuntimeGrid = !!i787[6]
  i786.lineWidth = i787[7]
  i786.gridSortingOrder = i787[8]
  request.r(i787[9], i787[10], 0, i786, 'lineMaterial')
  i786.runtimeDotsOnly = !!i787[11]
  i786.dotSize = i787[12]
  request.r(i787[13], i787[14], 0, i786, 'dotSprite')
  i786.dotSortingOrder = i787[15]
  i786.dotColor = new pc.Color(i787[16], i787[17], i787[18], i787[19])
  i786.drawRuntimeBackground = !!i787[20]
  i786.runtimeBackgroundColor = new pc.Color(i787[21], i787[22], i787[23], i787[24])
  i786.runtimeBackgroundPaddingCells = i787[25]
  i786.runtimeBackgroundSortingOrder = i787[26]
  i786.winDotTargetCellFill = i787[27]
  i786.winDotScaleDuration = i787[28]
  i786.winDotWaveDuration = i787[29]
  i786.winDotScaleCurve = new pc.AnimationCurve( { keys_flow: i787[30] } )
  return i786
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SpriteRenderer"] = function (request, data, root) {
  var i788 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SpriteRenderer' )
  var i789 = data
  i788.color = new pc.Color(i789[0], i789[1], i789[2], i789[3])
  request.r(i789[4], i789[5], 0, i788, 'sprite')
  i788.flipX = !!i789[6]
  i788.flipY = !!i789[7]
  i788.drawMode = i789[8]
  i788.size = new pc.Vec2( i789[9], i789[10] )
  i788.tileMode = i789[11]
  i788.adaptiveModeThreshold = i789[12]
  i788.maskInteraction = i789[13]
  i788.spriteSortPoint = i789[14]
  i788.enabled = !!i789[15]
  request.r(i789[16], i789[17], 0, i788, 'sharedMaterial')
  var i791 = i789[18]
  var i790 = []
  for(var i = 0; i < i791.length; i += 2) {
  request.r(i791[i + 0], i791[i + 1], 2, i790, '')
  }
  i788.sharedMaterials = i790
  i788.receiveShadows = !!i789[19]
  i788.shadowCastingMode = i789[20]
  i788.sortingLayerID = i789[21]
  i788.sortingOrder = i789[22]
  i788.lightmapIndex = i789[23]
  i788.lightmapSceneIndex = i789[24]
  i788.lightmapScaleOffset = new pc.Vec4( i789[25], i789[26], i789[27], i789[28] )
  i788.lightProbeUsage = i789[29]
  i788.reflectionProbeUsage = i789[30]
  return i788
}

Deserializers["GridWavyLineMesh"] = function (request, data, root) {
  var i792 = root || request.c( 'GridWavyLineMesh' )
  var i793 = data
  request.r(i793[0], i793[1], 0, i792, 'grid')
  request.r(i793[2], i793[3], 0, i792, 'meshFilter')
  request.r(i793[4], i793[5], 0, i792, 'meshRenderer')
  request.r(i793[6], i793[7], 0, i792, 'poly')
  request.r(i793[8], i793[9], 0, i792, 'destroyRoot')
  request.r(i793[10], i793[11], 0, i792, 'headPrefab')
  request.r(i793[12], i793[13], 0, i792, 'head')
  i792.headForwardOffsetCells = i793[14]
  i792.headSideOffsetCells = i793[15]
  i792.rotateHeadAlongDirection = !!i793[16]
  i792.headYOffsetWorld = i793[17]
  i792.headDownAlongLineCells = i793[18]
  i792.roundStartCap = !!i793[19]
  i792.startCapSegments = i793[20]
  i792.startCapRadiusMul = i793[21]
  var i795 = i793[22]
  var i794 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Vector2Int')))
  for(var i = 0; i < i795.length; i += 2) {
    i794.add(new pc.Vec2( i795[i + 0], i795[i + 1] ));
  }
  i792.turnCells = i794
  i792.lineWidth = i793[23]
  request.r(i793[24], i793[25], 0, i792, 'material')
  i792.showBlockedOutline = !!i793[26]
  i792.startFade = !!i793[27]
  i792.fadeStartLengthCells = i793[28]
  i792.fadeStartAlpha = i793[29]
  i792.fadeCurve = i793[30]
  i792.amplitudeCells = i793[31]
  i792.wavelengthCells = i793[32]
  i792.phase = i793[33]
  i792.uniformWave = !!i793[34]
  i792.uniformPhase = i793[35]
  i792.samplesPerCell = i793[36]
  i792.cornerRadiusCells = i793[37]
  i792.cornerSegments = i793[38]
  i792.cornerProtectCells = i793[39]
  i792.cornerProtectCurve = i793[40]
  i792.waveSmoothIters = i793[41]
  i792.cornerAmpMul = i793[42]
  i792.cornerSharpness = i793[43]
  i792.dampTailWaveWhileMoving = !!i793[44]
  i792.movingTailWaveAmpMul = i793[45]
  i792.movingTailWaveLengthCells = i793[46]
  i792.moveOnClick = !!i793[47]
  i792.moveSpeedCellsPerSec = i793[48]
  i792.moveSpeedMultiplier = i793[49]
  i792.smoothMovement = !!i793[50]
  i792.moveAccelerationCellsPerSec2 = i793[51]
  i792.moveDecelerationCellsPerSec2 = i793[52]
  i792.minMoveSpeedRatio = i793[53]
  i792.smoothMoveDistanceCells = i793[54]
  i792.returnAccelerationCellsPerSec2 = i793[55]
  i792.returnDecelerationCellsPerSec2 = i793[56]
  i792.moveForever = !!i793[57]
  i792.extraOutCells = i793[58]
  i792.destroyAfterMove = !!i793[59]
  i792.destroyDelay = i793[60]
  i792.blockIfAhead = !!i793[61]
  i792.lineLayerMask = UnityEngine.LayerMask.FromIntegerValue( i793[62] )
  i792.probeAheadCells = i793[63]
  i792.probeRadiusMul = i793[64]
  i792.returnToStartOnBlock = !!i793[65]
  i792.returnSpeedCellsPerSec = i793[66]
  i792.returnStopEpsCells = i793[67]
  i792.headAngleOffset = i793[68]
  i792.flipHeadWhenLeft = !!i793[69]
  i792.spineFacesLeftByDefault = !!i793[70]
  i792.maxSampleCount = i793[71]
  i792.colliderRebuildHzWhileMoving = i793[72]
  i792.blockCheckHzWhileMoving = i793[73]
  i792.tapMaxDuration = i793[74]
  i792.tapMaxMovePx = i793[75]
  return i792
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings"] = function (request, data, root) {
  var i798 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings' )
  var i799 = data
  i798.ambientIntensity = i799[0]
  i798.reflectionIntensity = i799[1]
  i798.ambientMode = i799[2]
  i798.ambientLight = new pc.Color(i799[3], i799[4], i799[5], i799[6])
  i798.ambientSkyColor = new pc.Color(i799[7], i799[8], i799[9], i799[10])
  i798.ambientGroundColor = new pc.Color(i799[11], i799[12], i799[13], i799[14])
  i798.ambientEquatorColor = new pc.Color(i799[15], i799[16], i799[17], i799[18])
  i798.fogColor = new pc.Color(i799[19], i799[20], i799[21], i799[22])
  i798.fogEndDistance = i799[23]
  i798.fogStartDistance = i799[24]
  i798.fogDensity = i799[25]
  i798.fog = !!i799[26]
  request.r(i799[27], i799[28], 0, i798, 'skybox')
  i798.fogMode = i799[29]
  var i801 = i799[30]
  var i800 = []
  for(var i = 0; i < i801.length; i += 1) {
    i800.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap', i801[i + 0]) );
  }
  i798.lightmaps = i800
  i798.lightProbes = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes', i799[31], i798.lightProbes)
  i798.lightmapsMode = i799[32]
  i798.mixedBakeMode = i799[33]
  i798.environmentLightingMode = i799[34]
  i798.ambientProbe = new pc.SphericalHarmonicsL2(i799[35])
  request.r(i799[36], i799[37], 0, i798, 'customReflection')
  request.r(i799[38], i799[39], 0, i798, 'defaultReflection')
  i798.defaultReflectionMode = i799[40]
  i798.defaultReflectionResolution = i799[41]
  i798.sunLightObjectId = i799[42]
  i798.pixelLightCount = i799[43]
  i798.defaultReflectionHDR = !!i799[44]
  i798.hasLightDataAsset = !!i799[45]
  i798.hasManualGenerate = !!i799[46]
  return i798
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap"] = function (request, data, root) {
  var i804 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap' )
  var i805 = data
  request.r(i805[0], i805[1], 0, i804, 'lightmapColor')
  request.r(i805[2], i805[3], 0, i804, 'lightmapDirection')
  request.r(i805[4], i805[5], 0, i804, 'shadowMask')
  return i804
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes"] = function (request, data, root) {
  var i806 = root || new UnityEngine.LightProbes()
  var i807 = data
  return i806
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader"] = function (request, data, root) {
  var i814 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader' )
  var i815 = data
  var i817 = i815[0]
  var i816 = new (System.Collections.Generic.List$1(Bridge.ns('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError')))
  for(var i = 0; i < i817.length; i += 1) {
    i816.add(request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError', i817[i + 0]));
  }
  i814.ShaderCompilationErrors = i816
  i814.name = i815[1]
  i814.guid = i815[2]
  var i819 = i815[3]
  var i818 = []
  for(var i = 0; i < i819.length; i += 1) {
    i818.push( i819[i + 0] );
  }
  i814.shaderDefinedKeywords = i818
  var i821 = i815[4]
  var i820 = []
  for(var i = 0; i < i821.length; i += 1) {
    i820.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass', i821[i + 0]) );
  }
  i814.passes = i820
  var i823 = i815[5]
  var i822 = []
  for(var i = 0; i < i823.length; i += 1) {
    i822.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass', i823[i + 0]) );
  }
  i814.usePasses = i822
  var i825 = i815[6]
  var i824 = []
  for(var i = 0; i < i825.length; i += 1) {
    i824.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue', i825[i + 0]) );
  }
  i814.defaultParameterValues = i824
  request.r(i815[7], i815[8], 0, i814, 'unityFallbackShader')
  i814.readDepth = !!i815[9]
  i814.hasDepthOnlyPass = !!i815[10]
  i814.isCreatedByShaderGraph = !!i815[11]
  i814.disableBatching = !!i815[12]
  i814.compiled = !!i815[13]
  return i814
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError"] = function (request, data, root) {
  var i828 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError' )
  var i829 = data
  i828.shaderName = i829[0]
  i828.errorMessage = i829[1]
  return i828
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass"] = function (request, data, root) {
  var i832 = root || new pc.UnityShaderPass()
  var i833 = data
  i832.id = i833[0]
  i832.subShaderIndex = i833[1]
  i832.name = i833[2]
  i832.passType = i833[3]
  i832.grabPassTextureName = i833[4]
  i832.usePass = !!i833[5]
  i832.zTest = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i833[6], i832.zTest)
  i832.zWrite = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i833[7], i832.zWrite)
  i832.culling = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i833[8], i832.culling)
  i832.blending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i833[9], i832.blending)
  i832.alphaBlending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i833[10], i832.alphaBlending)
  i832.colorWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i833[11], i832.colorWriteMask)
  i832.offsetUnits = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i833[12], i832.offsetUnits)
  i832.offsetFactor = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i833[13], i832.offsetFactor)
  i832.stencilRef = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i833[14], i832.stencilRef)
  i832.stencilReadMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i833[15], i832.stencilReadMask)
  i832.stencilWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i833[16], i832.stencilWriteMask)
  i832.stencilOp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i833[17], i832.stencilOp)
  i832.stencilOpFront = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i833[18], i832.stencilOpFront)
  i832.stencilOpBack = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i833[19], i832.stencilOpBack)
  var i835 = i833[20]
  var i834 = []
  for(var i = 0; i < i835.length; i += 1) {
    i834.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag', i835[i + 0]) );
  }
  i832.tags = i834
  var i837 = i833[21]
  var i836 = []
  for(var i = 0; i < i837.length; i += 1) {
    i836.push( i837[i + 0] );
  }
  i832.passDefinedKeywords = i836
  var i839 = i833[22]
  var i838 = []
  for(var i = 0; i < i839.length; i += 1) {
    i838.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup', i839[i + 0]) );
  }
  i832.passDefinedKeywordGroups = i838
  var i841 = i833[23]
  var i840 = []
  for(var i = 0; i < i841.length; i += 1) {
    i840.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i841[i + 0]) );
  }
  i832.variants = i840
  var i843 = i833[24]
  var i842 = []
  for(var i = 0; i < i843.length; i += 1) {
    i842.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i843[i + 0]) );
  }
  i832.excludedVariants = i842
  i832.hasDepthReader = !!i833[25]
  return i832
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value"] = function (request, data, root) {
  var i844 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value' )
  var i845 = data
  i844.val = i845[0]
  i844.name = i845[1]
  return i844
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending"] = function (request, data, root) {
  var i846 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending' )
  var i847 = data
  i846.src = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i847[0], i846.src)
  i846.dst = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i847[1], i846.dst)
  i846.op = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i847[2], i846.op)
  return i846
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp"] = function (request, data, root) {
  var i848 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp' )
  var i849 = data
  i848.pass = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i849[0], i848.pass)
  i848.fail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i849[1], i848.fail)
  i848.zFail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i849[2], i848.zFail)
  i848.comp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i849[3], i848.comp)
  return i848
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag"] = function (request, data, root) {
  var i852 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag' )
  var i853 = data
  i852.name = i853[0]
  i852.value = i853[1]
  return i852
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup"] = function (request, data, root) {
  var i856 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup' )
  var i857 = data
  var i859 = i857[0]
  var i858 = []
  for(var i = 0; i < i859.length; i += 1) {
    i858.push( i859[i + 0] );
  }
  i856.keywords = i858
  i856.hasDiscard = !!i857[1]
  return i856
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant"] = function (request, data, root) {
  var i862 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant' )
  var i863 = data
  i862.passId = i863[0]
  i862.subShaderIndex = i863[1]
  var i865 = i863[2]
  var i864 = []
  for(var i = 0; i < i865.length; i += 1) {
    i864.push( i865[i + 0] );
  }
  i862.keywords = i864
  i862.vertexProgram = i863[3]
  i862.fragmentProgram = i863[4]
  i862.exportedForWebGl2 = !!i863[5]
  i862.readDepth = !!i863[6]
  return i862
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass"] = function (request, data, root) {
  var i868 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass' )
  var i869 = data
  request.r(i869[0], i869[1], 0, i868, 'shader')
  i868.pass = i869[2]
  return i868
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue"] = function (request, data, root) {
  var i872 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue' )
  var i873 = data
  i872.name = i873[0]
  i872.type = i873[1]
  i872.value = new pc.Vec4( i873[2], i873[3], i873[4], i873[5] )
  i872.textureValue = i873[6]
  i872.shaderPropertyFlag = i873[7]
  return i872
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Sprite"] = function (request, data, root) {
  var i874 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Sprite' )
  var i875 = data
  i874.name = i875[0]
  request.r(i875[1], i875[2], 0, i874, 'texture')
  i874.aabb = i875[3]
  i874.vertices = i875[4]
  i874.triangles = i875[5]
  i874.textureRect = UnityEngine.Rect.MinMaxRect(i875[6], i875[7], i875[8], i875[9])
  i874.packedRect = UnityEngine.Rect.MinMaxRect(i875[10], i875[11], i875[12], i875[13])
  i874.border = new pc.Vec4( i875[14], i875[15], i875[16], i875[17] )
  i874.transparency = i875[18]
  i874.bounds = i875[19]
  i874.pixelsPerUnit = i875[20]
  i874.textureWidth = i875[21]
  i874.textureHeight = i875[22]
  i874.nativeSize = new pc.Vec2( i875[23], i875[24] )
  i874.pivot = new pc.Vec2( i875[25], i875[26] )
  i874.textureRectOffset = new pc.Vec2( i875[27], i875[28] )
  return i874
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font"] = function (request, data, root) {
  var i876 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font' )
  var i877 = data
  i876.name = i877[0]
  i876.ascent = i877[1]
  i876.originalLineHeight = i877[2]
  i876.fontSize = i877[3]
  var i879 = i877[4]
  var i878 = []
  for(var i = 0; i < i879.length; i += 1) {
    i878.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo', i879[i + 0]) );
  }
  i876.characterInfo = i878
  request.r(i877[5], i877[6], 0, i876, 'texture')
  i876.originalFontSize = i877[7]
  return i876
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo"] = function (request, data, root) {
  var i882 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo' )
  var i883 = data
  i882.index = i883[0]
  i882.advance = i883[1]
  i882.bearing = i883[2]
  i882.glyphWidth = i883[3]
  i882.glyphHeight = i883[4]
  i882.minX = i883[5]
  i882.maxX = i883[6]
  i882.minY = i883[7]
  i882.maxY = i883[8]
  i882.uvBottomLeftX = i883[9]
  i882.uvBottomLeftY = i883[10]
  i882.uvBottomRightX = i883[11]
  i882.uvBottomRightY = i883[12]
  i882.uvTopLeftX = i883[13]
  i882.uvTopLeftY = i883[14]
  i882.uvTopRightX = i883[15]
  i882.uvTopRightY = i883[16]
  return i882
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.TextAsset"] = function (request, data, root) {
  var i884 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.TextAsset' )
  var i885 = data
  i884.name = i885[0]
  i884.bytes64 = i885[1]
  i884.data = i885[2]
  return i884
}

Deserializers["UnityEngine.InputSystem.InputActionAsset"] = function (request, data, root) {
  var i886 = root || request.c( 'UnityEngine.InputSystem.InputActionAsset' )
  var i887 = data
  var i889 = i887[0]
  var i888 = []
  for(var i = 0; i < i889.length; i += 1) {
    i888.push( request.d('UnityEngine.InputSystem.InputActionMap', i889[i + 0]) );
  }
  i886.m_ActionMaps = i888
  var i891 = i887[1]
  var i890 = []
  for(var i = 0; i < i891.length; i += 1) {
    i890.push( request.d('UnityEngine.InputSystem.InputControlScheme', i891[i + 0]) );
  }
  i886.m_ControlSchemes = i890
  i886.m_IsProjectWide = !!i887[2]
  return i886
}

Deserializers["UnityEngine.InputSystem.InputActionMap"] = function (request, data, root) {
  var i894 = root || request.c( 'UnityEngine.InputSystem.InputActionMap' )
  var i895 = data
  i894.m_Name = i895[0]
  i894.m_Id = i895[1]
  request.r(i895[2], i895[3], 0, i894, 'm_Asset')
  var i897 = i895[4]
  var i896 = []
  for(var i = 0; i < i897.length; i += 1) {
    i896.push( request.d('UnityEngine.InputSystem.InputAction', i897[i + 0]) );
  }
  i894.m_Actions = i896
  var i899 = i895[5]
  var i898 = []
  for(var i = 0; i < i899.length; i += 1) {
    i898.push( request.d('UnityEngine.InputSystem.InputBinding', i899[i + 0]) );
  }
  i894.m_Bindings = i898
  return i894
}

Deserializers["UnityEngine.InputSystem.InputAction"] = function (request, data, root) {
  var i902 = root || request.c( 'UnityEngine.InputSystem.InputAction' )
  var i903 = data
  i902.m_Name = i903[0]
  i902.m_Type = i903[1]
  i902.m_ExpectedControlType = i903[2]
  i902.m_Id = i903[3]
  i902.m_Processors = i903[4]
  i902.m_Interactions = i903[5]
  var i905 = i903[6]
  var i904 = []
  for(var i = 0; i < i905.length; i += 1) {
    i904.push( request.d('UnityEngine.InputSystem.InputBinding', i905[i + 0]) );
  }
  i902.m_SingletonActionBindings = i904
  i902.m_Flags = i903[7]
  return i902
}

Deserializers["UnityEngine.InputSystem.InputBinding"] = function (request, data, root) {
  var i908 = root || request.c( 'UnityEngine.InputSystem.InputBinding' )
  var i909 = data
  i908.m_Name = i909[0]
  i908.m_Id = i909[1]
  i908.m_Path = i909[2]
  i908.m_Interactions = i909[3]
  i908.m_Processors = i909[4]
  i908.m_Groups = i909[5]
  i908.m_Action = i909[6]
  i908.m_Flags = i909[7]
  return i908
}

Deserializers["UnityEngine.InputSystem.InputControlScheme"] = function (request, data, root) {
  var i912 = root || request.c( 'UnityEngine.InputSystem.InputControlScheme' )
  var i913 = data
  i912.m_Name = i913[0]
  i912.m_BindingGroup = i913[1]
  var i915 = i913[2]
  var i914 = []
  for(var i = 0; i < i915.length; i += 1) {
    i914.push( request.d('UnityEngine.InputSystem.InputControlScheme+DeviceRequirement', i915[i + 0]) );
  }
  i912.m_DeviceRequirements = i914
  return i912
}

Deserializers["UnityEngine.InputSystem.InputControlScheme+DeviceRequirement"] = function (request, data, root) {
  var i918 = root || request.c( 'UnityEngine.InputSystem.InputControlScheme+DeviceRequirement' )
  var i919 = data
  i918.m_ControlPath = i919[0]
  i918.m_Flags = i919[1]
  return i918
}

Deserializers["UnityEngine.InputSystem.InputActionReference"] = function (request, data, root) {
  var i920 = root || request.c( 'UnityEngine.InputSystem.InputActionReference' )
  var i921 = data
  request.r(i921[0], i921[1], 0, i920, 'm_Asset')
  i920.m_ActionId = i921[2]
  return i920
}

Deserializers["Spine.Unity.SkeletonDataAsset"] = function (request, data, root) {
  var i922 = root || request.c( 'Spine.Unity.SkeletonDataAsset' )
  var i923 = data
  var i925 = i923[0]
  var i924 = []
  for(var i = 0; i < i925.length; i += 2) {
  request.r(i925[i + 0], i925[i + 1], 2, i924, '')
  }
  i922.atlasAssets = i924
  i922.scale = i923[1]
  request.r(i923[2], i923[3], 0, i922, 'skeletonJSON')
  i922.isUpgradingBlendModeMaterials = !!i923[4]
  i922.blendModeMaterials = request.d('Spine.Unity.BlendModeMaterials', i923[5], i922.blendModeMaterials)
  var i927 = i923[6]
  var i926 = new (System.Collections.Generic.List$1(Bridge.ns('Spine.Unity.SkeletonDataModifierAsset')))
  for(var i = 0; i < i927.length; i += 2) {
  request.r(i927[i + 0], i927[i + 1], 1, i926, '')
  }
  i922.skeletonDataModifiers = i926
  var i929 = i923[7]
  var i928 = []
  for(var i = 0; i < i929.length; i += 1) {
    i928.push( i929[i + 0] );
  }
  i922.fromAnimation = i928
  var i931 = i923[8]
  var i930 = []
  for(var i = 0; i < i931.length; i += 1) {
    i930.push( i931[i + 0] );
  }
  i922.toAnimation = i930
  i922.duration = i923[9]
  i922.defaultMix = i923[10]
  request.r(i923[11], i923[12], 0, i922, 'controller')
  return i922
}

Deserializers["Spine.Unity.BlendModeMaterials"] = function (request, data, root) {
  var i934 = root || request.c( 'Spine.Unity.BlendModeMaterials' )
  var i935 = data
  i934.applyAdditiveMaterial = !!i935[0]
  var i937 = i935[1]
  var i936 = new (System.Collections.Generic.List$1(Bridge.ns('Spine.Unity.BlendModeMaterials+ReplacementMaterial')))
  for(var i = 0; i < i937.length; i += 1) {
    i936.add(request.d('Spine.Unity.BlendModeMaterials+ReplacementMaterial', i937[i + 0]));
  }
  i934.additiveMaterials = i936
  var i939 = i935[2]
  var i938 = new (System.Collections.Generic.List$1(Bridge.ns('Spine.Unity.BlendModeMaterials+ReplacementMaterial')))
  for(var i = 0; i < i939.length; i += 1) {
    i938.add(request.d('Spine.Unity.BlendModeMaterials+ReplacementMaterial', i939[i + 0]));
  }
  i934.multiplyMaterials = i938
  var i941 = i935[3]
  var i940 = new (System.Collections.Generic.List$1(Bridge.ns('Spine.Unity.BlendModeMaterials+ReplacementMaterial')))
  for(var i = 0; i < i941.length; i += 1) {
    i940.add(request.d('Spine.Unity.BlendModeMaterials+ReplacementMaterial', i941[i + 0]));
  }
  i934.screenMaterials = i940
  i934.requiresBlendModeMaterials = !!i935[4]
  return i934
}

Deserializers["Spine.Unity.BlendModeMaterials+ReplacementMaterial"] = function (request, data, root) {
  var i944 = root || request.c( 'Spine.Unity.BlendModeMaterials+ReplacementMaterial' )
  var i945 = data
  i944.pageName = i945[0]
  request.r(i945[1], i945[2], 0, i944, 'material')
  return i944
}

Deserializers["Spine.Unity.SpineAtlasAsset"] = function (request, data, root) {
  var i948 = root || request.c( 'Spine.Unity.SpineAtlasAsset' )
  var i949 = data
  request.r(i949[0], i949[1], 0, i948, 'atlasFile')
  var i951 = i949[2]
  var i950 = []
  for(var i = 0; i < i951.length; i += 2) {
  request.r(i951[i + 0], i951[i + 1], 2, i950, '')
  }
  i948.materials = i950
  return i948
}

Deserializers["MonthlyArtConfig"] = function (request, data, root) {
  var i952 = root || request.c( 'MonthlyArtConfig' )
  var i953 = data
  var i955 = i953[0]
  var i954 = []
  for(var i = 0; i < i955.length; i += 1) {
    i954.push( request.d('MonthlyArtConfig+MonthArt', i955[i + 0]) );
  }
  i952.months = i954
  return i952
}

Deserializers["MonthlyArtConfig+MonthArt"] = function (request, data, root) {
  var i958 = root || request.c( 'MonthlyArtConfig+MonthArt' )
  var i959 = data
  request.r(i959[0], i959[1], 0, i958, 'baseSprite')
  request.r(i959[2], i959[3], 0, i958, 'fillSprite')
  return i958
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources"] = function (request, data, root) {
  var i960 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources' )
  var i961 = data
  var i963 = i961[0]
  var i962 = []
  for(var i = 0; i < i963.length; i += 1) {
    i962.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Resources+File', i963[i + 0]) );
  }
  i960.files = i962
  i960.componentToPrefabIds = i961[1]
  return i960
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources+File"] = function (request, data, root) {
  var i966 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources+File' )
  var i967 = data
  i966.path = i967[0]
  request.r(i967[1], i967[2], 0, i966, 'unityObject')
  return i966
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings"] = function (request, data, root) {
  var i968 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings' )
  var i969 = data
  var i971 = i969[0]
  var i970 = []
  for(var i = 0; i < i971.length; i += 1) {
    i970.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder', i971[i + 0]) );
  }
  i968.scriptsExecutionOrder = i970
  var i973 = i969[1]
  var i972 = []
  for(var i = 0; i < i973.length; i += 1) {
    i972.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer', i973[i + 0]) );
  }
  i968.sortingLayers = i972
  var i975 = i969[2]
  var i974 = []
  for(var i = 0; i < i975.length; i += 1) {
    i974.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer', i975[i + 0]) );
  }
  i968.cullingLayers = i974
  i968.timeSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings', i969[3], i968.timeSettings)
  i968.physicsSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings', i969[4], i968.physicsSettings)
  i968.physics2DSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings', i969[5], i968.physics2DSettings)
  i968.qualitySettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i969[6], i968.qualitySettings)
  i968.enableRealtimeShadows = !!i969[7]
  i968.enableAutoInstancing = !!i969[8]
  i968.enableStaticBatching = !!i969[9]
  i968.enableDynamicBatching = !!i969[10]
  i968.usePreservativeDynamicBatching = !!i969[11]
  i968.lightmapEncodingQuality = i969[12]
  i968.desiredColorSpace = i969[13]
  var i977 = i969[14]
  var i976 = []
  for(var i = 0; i < i977.length; i += 1) {
    i976.push( i977[i + 0] );
  }
  i968.allTags = i976
  return i968
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder"] = function (request, data, root) {
  var i980 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder' )
  var i981 = data
  i980.name = i981[0]
  i980.value = i981[1]
  return i980
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer"] = function (request, data, root) {
  var i984 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer' )
  var i985 = data
  i984.id = i985[0]
  i984.name = i985[1]
  i984.value = i985[2]
  return i984
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer"] = function (request, data, root) {
  var i988 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer' )
  var i989 = data
  i988.id = i989[0]
  i988.name = i989[1]
  return i988
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings"] = function (request, data, root) {
  var i990 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings' )
  var i991 = data
  i990.fixedDeltaTime = i991[0]
  i990.maximumDeltaTime = i991[1]
  i990.timeScale = i991[2]
  i990.maximumParticleTimestep = i991[3]
  return i990
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings"] = function (request, data, root) {
  var i992 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings' )
  var i993 = data
  i992.gravity = new pc.Vec3( i993[0], i993[1], i993[2] )
  i992.defaultSolverIterations = i993[3]
  i992.bounceThreshold = i993[4]
  i992.autoSyncTransforms = !!i993[5]
  i992.autoSimulation = !!i993[6]
  var i995 = i993[7]
  var i994 = []
  for(var i = 0; i < i995.length; i += 1) {
    i994.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask', i995[i + 0]) );
  }
  i992.collisionMatrix = i994
  return i992
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask"] = function (request, data, root) {
  var i998 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask' )
  var i999 = data
  i998.enabled = !!i999[0]
  i998.layerId = i999[1]
  i998.otherLayerId = i999[2]
  return i998
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings"] = function (request, data, root) {
  var i1000 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings' )
  var i1001 = data
  request.r(i1001[0], i1001[1], 0, i1000, 'material')
  i1000.gravity = new pc.Vec2( i1001[2], i1001[3] )
  i1000.positionIterations = i1001[4]
  i1000.velocityIterations = i1001[5]
  i1000.velocityThreshold = i1001[6]
  i1000.maxLinearCorrection = i1001[7]
  i1000.maxAngularCorrection = i1001[8]
  i1000.maxTranslationSpeed = i1001[9]
  i1000.maxRotationSpeed = i1001[10]
  i1000.baumgarteScale = i1001[11]
  i1000.baumgarteTOIScale = i1001[12]
  i1000.timeToSleep = i1001[13]
  i1000.linearSleepTolerance = i1001[14]
  i1000.angularSleepTolerance = i1001[15]
  i1000.defaultContactOffset = i1001[16]
  i1000.autoSimulation = !!i1001[17]
  i1000.queriesHitTriggers = !!i1001[18]
  i1000.queriesStartInColliders = !!i1001[19]
  i1000.callbacksOnDisable = !!i1001[20]
  i1000.reuseCollisionCallbacks = !!i1001[21]
  i1000.autoSyncTransforms = !!i1001[22]
  var i1003 = i1001[23]
  var i1002 = []
  for(var i = 0; i < i1003.length; i += 1) {
    i1002.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask', i1003[i + 0]) );
  }
  i1000.collisionMatrix = i1002
  return i1000
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask"] = function (request, data, root) {
  var i1006 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask' )
  var i1007 = data
  i1006.enabled = !!i1007[0]
  i1006.layerId = i1007[1]
  i1006.otherLayerId = i1007[2]
  return i1006
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.QualitySettings"] = function (request, data, root) {
  var i1008 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.QualitySettings' )
  var i1009 = data
  var i1011 = i1009[0]
  var i1010 = []
  for(var i = 0; i < i1011.length; i += 1) {
    i1010.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i1011[i + 0]) );
  }
  i1008.qualityLevels = i1010
  var i1013 = i1009[1]
  var i1012 = []
  for(var i = 0; i < i1013.length; i += 1) {
    i1012.push( i1013[i + 0] );
  }
  i1008.names = i1012
  i1008.shadows = i1009[2]
  i1008.anisotropicFiltering = i1009[3]
  i1008.antiAliasing = i1009[4]
  i1008.lodBias = i1009[5]
  i1008.shadowCascades = i1009[6]
  i1008.shadowDistance = i1009[7]
  i1008.shadowmaskMode = i1009[8]
  i1008.shadowProjection = i1009[9]
  i1008.shadowResolution = i1009[10]
  i1008.softParticles = !!i1009[11]
  i1008.softVegetation = !!i1009[12]
  i1008.activeColorSpace = i1009[13]
  i1008.desiredColorSpace = i1009[14]
  i1008.masterTextureLimit = i1009[15]
  i1008.maxQueuedFrames = i1009[16]
  i1008.particleRaycastBudget = i1009[17]
  i1008.pixelLightCount = i1009[18]
  i1008.realtimeReflectionProbes = !!i1009[19]
  i1008.shadowCascade2Split = i1009[20]
  i1008.shadowCascade4Split = new pc.Vec3( i1009[21], i1009[22], i1009[23] )
  i1008.streamingMipmapsActive = !!i1009[24]
  i1008.vSyncCount = i1009[25]
  i1008.asyncUploadBufferSize = i1009[26]
  i1008.asyncUploadTimeSlice = i1009[27]
  i1008.billboardsFaceCameraPosition = !!i1009[28]
  i1008.shadowNearPlaneOffset = i1009[29]
  i1008.streamingMipmapsMemoryBudget = i1009[30]
  i1008.maximumLODLevel = i1009[31]
  i1008.streamingMipmapsAddAllCameras = !!i1009[32]
  i1008.streamingMipmapsMaxLevelReduction = i1009[33]
  i1008.streamingMipmapsRenderersPerFrame = i1009[34]
  i1008.resolutionScalingFixedDPIFactor = i1009[35]
  i1008.streamingMipmapsMaxFileIORequests = i1009[36]
  i1008.currentQualityLevel = i1009[37]
  return i1008
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame"] = function (request, data, root) {
  var i1018 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame' )
  var i1019 = data
  i1018.weight = i1019[0]
  i1018.vertices = i1019[1]
  i1018.normals = i1019[2]
  i1018.tangents = i1019[3]
  return i1018
}

Deserializers.fields = {"Luna.Unity.DTO.UnityEngine.Textures.Texture2D":{"name":0,"width":1,"height":2,"mipmapCount":3,"anisoLevel":4,"filterMode":5,"hdr":6,"format":7,"wrapMode":8,"alphaIsTransparency":9,"alphaSource":10,"graphicsFormat":11,"sRGBTexture":12,"desiredColorSpace":13,"wrapU":14,"wrapV":15},"Luna.Unity.DTO.UnityEngine.Assets.Material":{"name":0,"shader":1,"renderQueue":3,"enableInstancing":4,"floatParameters":5,"colorParameters":6,"vectorParameters":7,"textureParameters":8,"materialFlags":9},"Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag":{"name":0,"enabled":1},"Luna.Unity.DTO.UnityEngine.Components.RectTransform":{"pivot":0,"anchorMin":2,"anchorMax":4,"sizeDelta":6,"anchoredPosition3D":8,"rotation":11,"scale":15},"Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer":{"cullTransparentMesh":0},"Luna.Unity.DTO.UnityEngine.Scene.GameObject":{"name":0,"tagId":1,"enabled":2,"isStatic":3,"layer":4},"Luna.Unity.DTO.UnityEngine.Components.Transform":{"position":0,"scale":3,"rotation":6},"Luna.Unity.DTO.UnityEngine.Components.MeshFilter":{"sharedMesh":0},"Luna.Unity.DTO.UnityEngine.Components.MeshRenderer":{"additionalVertexStreams":0,"enabled":2,"sharedMaterial":3,"sharedMaterials":5,"receiveShadows":6,"shadowCastingMode":7,"sortingLayerID":8,"sortingOrder":9,"lightmapIndex":10,"lightmapSceneIndex":11,"lightmapScaleOffset":12,"lightProbeUsage":16,"reflectionProbeUsage":17},"Luna.Unity.DTO.UnityEngine.Assets.Mesh":{"name":0,"halfPrecision":1,"useSimplification":2,"useUInt32IndexFormat":3,"vertexCount":4,"aabb":5,"streams":6,"vertices":7,"subMeshes":8,"bindposes":9,"blendShapes":10},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh":{"triangles":0},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape":{"name":0,"frames":1},"Luna.Unity.DTO.UnityEngine.Scene.Scene":{"name":0,"index":1,"startup":2},"Luna.Unity.DTO.UnityEngine.Components.Camera":{"aspect":0,"orthographic":1,"orthographicSize":2,"backgroundColor":3,"nearClipPlane":7,"farClipPlane":8,"fieldOfView":9,"depth":10,"clearFlags":11,"cullingMask":12,"rect":13,"targetTexture":14,"usePhysicalProperties":16,"focalLength":17,"sensorSize":18,"lensShift":20,"gateFit":22,"commandBufferCount":23,"cameraType":24,"enabled":25},"Luna.Unity.DTO.UnityEngine.Components.ParticleSystem":{"main":0,"colorBySpeed":1,"colorOverLifetime":2,"emission":3,"rotationBySpeed":4,"rotationOverLifetime":5,"shape":6,"sizeBySpeed":7,"sizeOverLifetime":8,"textureSheetAnimation":9,"velocityOverLifetime":10,"noise":11,"inheritVelocity":12,"forceOverLifetime":13,"limitVelocityOverLifetime":14,"useAutoRandomSeed":15,"randomSeed":16},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule":{"duration":0,"loop":1,"prewarm":2,"startDelay":3,"startLifetime":4,"startSpeed":5,"startSize3D":6,"startSizeX":7,"startSizeY":8,"startSizeZ":9,"startRotation3D":10,"startRotationX":11,"startRotationY":12,"startRotationZ":13,"startColor":14,"gravityModifier":15,"simulationSpace":16,"customSimulationSpace":17,"simulationSpeed":19,"useUnscaledTime":20,"scalingMode":21,"playOnAwake":22,"maxParticles":23,"emitterVelocityMode":24,"stopAction":25},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve":{"mode":0,"curveMin":1,"curveMax":2,"curveMultiplier":3,"constantMin":4,"constantMax":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient":{"mode":0,"gradientMin":1,"gradientMax":2,"colorMin":3,"colorMax":7},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient":{"mode":0,"colorKeys":1,"alphaKeys":2},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey":{"color":0,"time":4},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey":{"alpha":0,"time":1},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule":{"enabled":0,"color":1,"range":2},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule":{"enabled":0,"color":1},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule":{"enabled":0,"rateOverTime":1,"rateOverDistance":2,"bursts":3},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst":{"count":0,"cycleCount":1,"minCount":2,"maxCount":3,"repeatInterval":4,"time":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4,"range":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule":{"enabled":0,"shapeType":1,"randomDirectionAmount":2,"sphericalDirectionAmount":3,"randomPositionAmount":4,"alignToDirection":5,"radius":6,"radiusMode":7,"radiusSpread":8,"radiusSpeed":9,"radiusThickness":10,"angle":11,"length":12,"boxThickness":13,"meshShapeType":16,"mesh":17,"meshRenderer":19,"skinnedMeshRenderer":21,"useMeshMaterialIndex":23,"meshMaterialIndex":24,"useMeshColors":25,"normalOffset":26,"arc":27,"arcMode":28,"arcSpread":29,"arcSpeed":30,"donutRadius":31,"position":32,"rotation":35,"scale":38},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4,"range":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule":{"enabled":0,"mode":1,"animation":2,"numTilesX":3,"numTilesY":4,"useRandomRow":5,"frameOverTime":6,"startFrame":7,"cycleCount":8,"rowIndex":9,"flipU":10,"flipV":11,"spriteCount":12,"sprites":13},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"radial":4,"speedModifier":5,"space":6,"orbitalX":7,"orbitalY":8,"orbitalZ":9,"orbitalOffsetX":10,"orbitalOffsetY":11,"orbitalOffsetZ":12},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule":{"enabled":0,"separateAxes":1,"strengthX":2,"strengthY":3,"strengthZ":4,"frequency":5,"damping":6,"octaveCount":7,"octaveMultiplier":8,"octaveScale":9,"quality":10,"scrollSpeed":11,"scrollSpeedMultiplier":12,"remapEnabled":13,"remapX":14,"remapY":15,"remapZ":16,"positionAmount":17,"rotationAmount":18,"sizeAmount":19},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule":{"enabled":0,"mode":1,"curve":2},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"space":4,"randomized":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule":{"enabled":0,"limit":1,"limitX":2,"limitY":3,"limitZ":4,"dampen":5,"separateAxes":6,"space":7,"drag":8,"multiplyDragByParticleSize":9,"multiplyDragByParticleVelocity":10},"Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer":{"mesh":0,"meshCount":2,"activeVertexStreamsCount":3,"alignment":4,"renderMode":5,"sortMode":6,"lengthScale":7,"velocityScale":8,"cameraVelocityScale":9,"normalDirection":10,"sortingFudge":11,"minParticleSize":12,"maxParticleSize":13,"pivot":14,"trailMaterial":17,"applyActiveColorSpace":19,"enabled":20,"sharedMaterial":21,"sharedMaterials":23,"receiveShadows":24,"shadowCastingMode":25,"sortingLayerID":26,"sortingOrder":27,"lightmapIndex":28,"lightmapSceneIndex":29,"lightmapScaleOffset":30,"lightProbeUsage":34,"reflectionProbeUsage":35},"Luna.Unity.DTO.UnityEngine.Components.Canvas":{"planeDistance":0,"referencePixelsPerUnit":1,"isFallbackOverlay":2,"renderMode":3,"renderOrder":4,"sortingLayerName":5,"sortingOrder":6,"scaleFactor":7,"worldCamera":8,"overrideSorting":10,"pixelPerfect":11,"targetDisplay":12,"overridePixelPerfect":13,"enabled":14},"Luna.Unity.DTO.UnityEngine.Components.SpriteRenderer":{"color":0,"sprite":4,"flipX":6,"flipY":7,"drawMode":8,"size":9,"tileMode":11,"adaptiveModeThreshold":12,"maskInteraction":13,"spriteSortPoint":14,"enabled":15,"sharedMaterial":16,"sharedMaterials":18,"receiveShadows":19,"shadowCastingMode":20,"sortingLayerID":21,"sortingOrder":22,"lightmapIndex":23,"lightmapSceneIndex":24,"lightmapScaleOffset":25,"lightProbeUsage":29,"reflectionProbeUsage":30},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings":{"ambientIntensity":0,"reflectionIntensity":1,"ambientMode":2,"ambientLight":3,"ambientSkyColor":7,"ambientGroundColor":11,"ambientEquatorColor":15,"fogColor":19,"fogEndDistance":23,"fogStartDistance":24,"fogDensity":25,"fog":26,"skybox":27,"fogMode":29,"lightmaps":30,"lightProbes":31,"lightmapsMode":32,"mixedBakeMode":33,"environmentLightingMode":34,"ambientProbe":35,"customReflection":36,"defaultReflection":38,"defaultReflectionMode":40,"defaultReflectionResolution":41,"sunLightObjectId":42,"pixelLightCount":43,"defaultReflectionHDR":44,"hasLightDataAsset":45,"hasManualGenerate":46},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap":{"lightmapColor":0,"lightmapDirection":2,"shadowMask":4},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes":{"bakedProbes":0,"positions":1,"hullRays":2,"tetrahedra":3,"neighbours":4,"matrices":5},"Luna.Unity.DTO.UnityEngine.Assets.Shader":{"ShaderCompilationErrors":0,"name":1,"guid":2,"shaderDefinedKeywords":3,"passes":4,"usePasses":5,"defaultParameterValues":6,"unityFallbackShader":7,"readDepth":9,"hasDepthOnlyPass":10,"isCreatedByShaderGraph":11,"disableBatching":12,"compiled":13},"Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError":{"shaderName":0,"errorMessage":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass":{"id":0,"subShaderIndex":1,"name":2,"passType":3,"grabPassTextureName":4,"usePass":5,"zTest":6,"zWrite":7,"culling":8,"blending":9,"alphaBlending":10,"colorWriteMask":11,"offsetUnits":12,"offsetFactor":13,"stencilRef":14,"stencilReadMask":15,"stencilWriteMask":16,"stencilOp":17,"stencilOpFront":18,"stencilOpBack":19,"tags":20,"passDefinedKeywords":21,"passDefinedKeywordGroups":22,"variants":23,"excludedVariants":24,"hasDepthReader":25},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value":{"val":0,"name":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending":{"src":0,"dst":1,"op":2},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp":{"pass":0,"fail":1,"zFail":2,"comp":3},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup":{"keywords":0,"hasDiscard":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant":{"passId":0,"subShaderIndex":1,"keywords":2,"vertexProgram":3,"fragmentProgram":4,"exportedForWebGl2":5,"readDepth":6},"Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass":{"shader":0,"pass":2},"Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue":{"name":0,"type":1,"value":2,"textureValue":6,"shaderPropertyFlag":7},"Luna.Unity.DTO.UnityEngine.Textures.Sprite":{"name":0,"texture":1,"aabb":3,"vertices":4,"triangles":5,"textureRect":6,"packedRect":10,"border":14,"transparency":18,"bounds":19,"pixelsPerUnit":20,"textureWidth":21,"textureHeight":22,"nativeSize":23,"pivot":25,"textureRectOffset":27},"Luna.Unity.DTO.UnityEngine.Assets.Font":{"name":0,"ascent":1,"originalLineHeight":2,"fontSize":3,"characterInfo":4,"texture":5,"originalFontSize":7},"Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo":{"index":0,"advance":1,"bearing":2,"glyphWidth":3,"glyphHeight":4,"minX":5,"maxX":6,"minY":7,"maxY":8,"uvBottomLeftX":9,"uvBottomLeftY":10,"uvBottomRightX":11,"uvBottomRightY":12,"uvTopLeftX":13,"uvTopLeftY":14,"uvTopRightX":15,"uvTopRightY":16},"Luna.Unity.DTO.UnityEngine.Assets.TextAsset":{"name":0,"bytes64":1,"data":2},"Luna.Unity.DTO.UnityEngine.Assets.Resources":{"files":0,"componentToPrefabIds":1},"Luna.Unity.DTO.UnityEngine.Assets.Resources+File":{"path":0,"unityObject":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings":{"scriptsExecutionOrder":0,"sortingLayers":1,"cullingLayers":2,"timeSettings":3,"physicsSettings":4,"physics2DSettings":5,"qualitySettings":6,"enableRealtimeShadows":7,"enableAutoInstancing":8,"enableStaticBatching":9,"enableDynamicBatching":10,"usePreservativeDynamicBatching":11,"lightmapEncodingQuality":12,"desiredColorSpace":13,"allTags":14},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer":{"id":0,"name":1,"value":2},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer":{"id":0,"name":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings":{"fixedDeltaTime":0,"maximumDeltaTime":1,"timeScale":2,"maximumParticleTimestep":3},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings":{"gravity":0,"defaultSolverIterations":3,"bounceThreshold":4,"autoSyncTransforms":5,"autoSimulation":6,"collisionMatrix":7},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask":{"enabled":0,"layerId":1,"otherLayerId":2},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings":{"material":0,"gravity":2,"positionIterations":4,"velocityIterations":5,"velocityThreshold":6,"maxLinearCorrection":7,"maxAngularCorrection":8,"maxTranslationSpeed":9,"maxRotationSpeed":10,"baumgarteScale":11,"baumgarteTOIScale":12,"timeToSleep":13,"linearSleepTolerance":14,"angularSleepTolerance":15,"defaultContactOffset":16,"autoSimulation":17,"queriesHitTriggers":18,"queriesStartInColliders":19,"callbacksOnDisable":20,"reuseCollisionCallbacks":21,"autoSyncTransforms":22,"collisionMatrix":23},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask":{"enabled":0,"layerId":1,"otherLayerId":2},"Luna.Unity.DTO.UnityEngine.Assets.QualitySettings":{"qualityLevels":0,"names":1,"shadows":2,"anisotropicFiltering":3,"antiAliasing":4,"lodBias":5,"shadowCascades":6,"shadowDistance":7,"shadowmaskMode":8,"shadowProjection":9,"shadowResolution":10,"softParticles":11,"softVegetation":12,"activeColorSpace":13,"desiredColorSpace":14,"masterTextureLimit":15,"maxQueuedFrames":16,"particleRaycastBudget":17,"pixelLightCount":18,"realtimeReflectionProbes":19,"shadowCascade2Split":20,"shadowCascade4Split":21,"streamingMipmapsActive":24,"vSyncCount":25,"asyncUploadBufferSize":26,"asyncUploadTimeSlice":27,"billboardsFaceCameraPosition":28,"shadowNearPlaneOffset":29,"streamingMipmapsMemoryBudget":30,"maximumLODLevel":31,"streamingMipmapsAddAllCameras":32,"streamingMipmapsMaxLevelReduction":33,"streamingMipmapsRenderersPerFrame":34,"resolutionScalingFixedDPIFactor":35,"streamingMipmapsMaxFileIORequests":36,"currentQualityLevel":37},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame":{"weight":0,"vertices":1,"normals":2,"tangents":3}}

Deserializers.requiredComponents = {"55":[56],"57":[56],"58":[56],"59":[56],"60":[56],"61":[56],"62":[63],"64":[31],"65":[66],"67":[66],"68":[66],"69":[66],"70":[66],"71":[66],"72":[66],"73":[74],"75":[74],"76":[74],"77":[74],"78":[74],"79":[74],"80":[74],"81":[74],"82":[74],"83":[74],"84":[74],"85":[74],"86":[74],"87":[31],"88":[29],"89":[90],"91":[90],"41":[1],"51":[28,29],"92":[93],"94":[95],"96":[29,28],"97":[95],"98":[95],"99":[100],"101":[100],"102":[95],"103":[104],"105":[50],"106":[104],"107":[1],"108":[1],"43":[41],"4":[2,1],"109":[1],"42":[41],"21":[1],"110":[1],"26":[1],"111":[1],"112":[1],"113":[1],"20":[1],"19":[1],"114":[1],"115":[2,1],"116":[1],"117":[1],"18":[1],"118":[1],"9":[2,1],"119":[1],"120":[37],"121":[37],"122":[37],"123":[37],"124":[31],"125":[31],"38":[37],"126":[41],"127":[128],"129":[31],"130":[1],"30":[28,29],"15":[2,1],"131":[132,28,29],"95":[28,29],"133":[29,28],"134":[66],"135":[74],"136":[137],"138":[100],"139":[28,29],"140":[1],"141":[29,1],"142":[1,2],"143":[1],"144":[2,1],"145":[29],"146":[2,1],"147":[1],"148":[104]}

Deserializers.types = ["UnityEngine.Shader","UnityEngine.RectTransform","UnityEngine.CanvasRenderer","UnityEngine.EventSystems.UIBehaviour","UnityEngine.UI.Image","UnityEngine.Sprite","UnityEngine.MonoBehaviour","PanelLock","UIPanelSlider","UnityEngine.UI.Text","UnityEngine.Font","UnityEngine.UI.Outline","PanelHome","HomeLevelItemUI","UnityEngine.UI.Button","Spine.Unity.SkeletonGraphic","Spine.Unity.SkeletonDataAsset","UnityEngine.Material","UnityEngine.UI.ScrollRect","UnityEngine.UI.Mask","UnityEngine.UI.VerticalLayoutGroup","UnityEngine.UI.ContentSizeFitter","UnityEngine.Texture2D","PanelCalendar","MonthlyArtConfig","UnityEngine.GameObject","UnityEngine.UI.HorizontalLayoutGroup","UnityEngine.Transform","UnityEngine.MeshFilter","UnityEngine.MeshRenderer","Spine.Unity.SkeletonAnimation","UnityEngine.Camera","UnityEngine.AudioListener","CameraZoomController","BoardPanController","UnityEngine.ParticleSystem","UnityEngine.ParticleSystemRenderer","UnityEngine.EventSystems.EventSystem","UnityEngine.InputSystem.UI.InputSystemUIInputModule","UnityEngine.InputSystem.InputActionAsset","UnityEngine.InputSystem.InputActionReference","UnityEngine.Canvas","UnityEngine.UI.CanvasScaler","UnityEngine.UI.GraphicRaycaster","UIManager","TabTransitionController","GameManagerTemp","UIBoot","Level_0","GridManager","UnityEngine.SpriteRenderer","GridWavyLineMesh","UnityEngine.Mesh","Spine.Unity.SpineAtlasAsset","UnityEngine.TextAsset","UnityEngine.AudioLowPassFilter","UnityEngine.AudioBehaviour","UnityEngine.AudioHighPassFilter","UnityEngine.AudioReverbFilter","UnityEngine.AudioDistortionFilter","UnityEngine.AudioEchoFilter","UnityEngine.AudioChorusFilter","UnityEngine.Cloth","UnityEngine.SkinnedMeshRenderer","UnityEngine.FlareLayer","UnityEngine.ConstantForce","UnityEngine.Rigidbody","UnityEngine.Joint","UnityEngine.HingeJoint","UnityEngine.SpringJoint","UnityEngine.FixedJoint","UnityEngine.CharacterJoint","UnityEngine.ConfigurableJoint","UnityEngine.CompositeCollider2D","UnityEngine.Rigidbody2D","UnityEngine.Joint2D","UnityEngine.AnchoredJoint2D","UnityEngine.SpringJoint2D","UnityEngine.DistanceJoint2D","UnityEngine.FrictionJoint2D","UnityEngine.HingeJoint2D","UnityEngine.RelativeJoint2D","UnityEngine.SliderJoint2D","UnityEngine.TargetJoint2D","UnityEngine.FixedJoint2D","UnityEngine.WheelJoint2D","UnityEngine.ConstantForce2D","UnityEngine.StreamingController","UnityEngine.TextMesh","UnityEngine.Tilemaps.TilemapRenderer","UnityEngine.Tilemaps.Tilemap","UnityEngine.Tilemaps.TilemapCollider2D","Spine.Unity.Examples.BasicPlatformerController","UnityEngine.CharacterController","Spine.Unity.Examples.SkeletonGhost","Spine.Unity.SkeletonRenderer","Spine.Unity.Examples.RenderExistingMesh","Spine.Unity.Examples.SkeletonRagdoll","Spine.Unity.Examples.SkeletonRagdoll2D","Spine.Unity.Examples.SkeletonUtilityEyeConstraint","Spine.Unity.SkeletonUtilityBone","Spine.Unity.Examples.SkeletonUtilityGroundConstraint","Spine.Unity.Examples.SpineGauge","Unity.VisualScripting.SceneVariables","Unity.VisualScripting.Variables","UnityEngine.U2D.Animation.SpriteSkin","Unity.VisualScripting.ScriptMachine","UnityEngine.UI.Dropdown","UnityEngine.UI.Graphic","UnityEngine.UI.AspectRatioFitter","UnityEngine.UI.GridLayoutGroup","UnityEngine.UI.HorizontalOrVerticalLayoutGroup","UnityEngine.UI.LayoutElement","UnityEngine.UI.LayoutGroup","UnityEngine.UI.MaskableGraphic","UnityEngine.UI.RawImage","UnityEngine.UI.RectMask2D","UnityEngine.UI.Scrollbar","UnityEngine.UI.Slider","UnityEngine.UI.Toggle","UnityEngine.EventSystems.BaseInputModule","UnityEngine.EventSystems.PointerInputModule","UnityEngine.EventSystems.StandaloneInputModule","UnityEngine.EventSystems.TouchInputModule","UnityEngine.EventSystems.Physics2DRaycaster","UnityEngine.EventSystems.PhysicsRaycaster","UnityEngine.InputSystem.UI.TrackedDeviceRaycaster","UnityEngine.U2D.SpriteShapeController","UnityEngine.U2D.SpriteShapeRenderer","UnityEngine.U2D.PixelPerfectCamera","Spine.Unity.BoneFollowerGraphic","Spine.Unity.SkeletonMecanim","UnityEngine.Animator","Spine.Unity.SkeletonPartsRenderer","Spine.Unity.FollowLocationRigidbody","Spine.Unity.FollowLocationRigidbody2D","Spine.Unity.SkeletonUtility","Spine.Unity.ISkeletonAnimation","Spine.Unity.SkeletonUtilityConstraint","UnityEngine.Splines.SplineExtrude","TMPro.TextContainer","TMPro.TextMeshPro","TMPro.TextMeshProUGUI","TMPro.TMP_Dropdown","TMPro.TMP_SelectionCaret","TMPro.TMP_SubMesh","TMPro.TMP_SubMeshUI","TMPro.TMP_Text","Unity.VisualScripting.StateMachine"]

Deserializers.unityVersion = "2022.3.62f3";

Deserializers.productName = "Test Playable Ads";

Deserializers.lunaInitializationTime = "05/14/2026 06:51:00";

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

Deserializers.runtimeAnalysisExcludedClassesCount = "2074";

Deserializers.runtimeAnalysisExcludedMethodsCount = "5301";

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

Deserializers.buildID = "a6b694d7-884f-4aa5-ac55-ce3b69e1cf70";

Deserializers.runtimeInitializeOnLoadInfos = [[["UnityEngine","Experimental","Rendering","ScriptableRuntimeReflectionSystemSettings","ScriptingDirtyReflectionSystemInstance"]],[["DG","Tweening","DOTween","RuntimeOnLoad"],["UnityEngine","InputSystem","InputSystem","RunInitialUpdate"],["Unity","VisualScripting","RuntimeVSUsageUtility","RuntimeInitializeOnLoadBeforeSceneLoad"]],[["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"]],[],[["Spine","Unity","AttachmentTools","AtlasUtilities","Init"],["UnityEngine","InputSystem","UI","InputSystemUIInputModule","ResetDefaultActions"],["UnityEngine","InputSystem","InputSystem","RunInitializeInPlayer"]]];

Deserializers.typeNameToIdMap = function(){ var i = 0; return Deserializers.types.reduce( function( res, item ) { res[ item ] = i++; return res; }, {} ) }()

