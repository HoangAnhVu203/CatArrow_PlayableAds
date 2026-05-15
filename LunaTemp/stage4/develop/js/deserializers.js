var Deserializers = {}
Deserializers["UnityEngine.JointSpring"] = function (request, data, root) {
  var i1530 = root || request.c( 'UnityEngine.JointSpring' )
  var i1531 = data
  i1530.spring = i1531[0]
  i1530.damper = i1531[1]
  i1530.targetPosition = i1531[2]
  return i1530
}

Deserializers["UnityEngine.JointMotor"] = function (request, data, root) {
  var i1532 = root || request.c( 'UnityEngine.JointMotor' )
  var i1533 = data
  i1532.m_TargetVelocity = i1533[0]
  i1532.m_Force = i1533[1]
  i1532.m_FreeSpin = i1533[2]
  return i1532
}

Deserializers["UnityEngine.JointLimits"] = function (request, data, root) {
  var i1534 = root || request.c( 'UnityEngine.JointLimits' )
  var i1535 = data
  i1534.m_Min = i1535[0]
  i1534.m_Max = i1535[1]
  i1534.m_Bounciness = i1535[2]
  i1534.m_BounceMinVelocity = i1535[3]
  i1534.m_ContactDistance = i1535[4]
  i1534.minBounce = i1535[5]
  i1534.maxBounce = i1535[6]
  return i1534
}

Deserializers["UnityEngine.JointDrive"] = function (request, data, root) {
  var i1536 = root || request.c( 'UnityEngine.JointDrive' )
  var i1537 = data
  i1536.m_PositionSpring = i1537[0]
  i1536.m_PositionDamper = i1537[1]
  i1536.m_MaximumForce = i1537[2]
  i1536.m_UseAcceleration = i1537[3]
  return i1536
}

Deserializers["UnityEngine.SoftJointLimitSpring"] = function (request, data, root) {
  var i1538 = root || request.c( 'UnityEngine.SoftJointLimitSpring' )
  var i1539 = data
  i1538.m_Spring = i1539[0]
  i1538.m_Damper = i1539[1]
  return i1538
}

Deserializers["UnityEngine.SoftJointLimit"] = function (request, data, root) {
  var i1540 = root || request.c( 'UnityEngine.SoftJointLimit' )
  var i1541 = data
  i1540.m_Limit = i1541[0]
  i1540.m_Bounciness = i1541[1]
  i1540.m_ContactDistance = i1541[2]
  return i1540
}

Deserializers["UnityEngine.WheelFrictionCurve"] = function (request, data, root) {
  var i1542 = root || request.c( 'UnityEngine.WheelFrictionCurve' )
  var i1543 = data
  i1542.m_ExtremumSlip = i1543[0]
  i1542.m_ExtremumValue = i1543[1]
  i1542.m_AsymptoteSlip = i1543[2]
  i1542.m_AsymptoteValue = i1543[3]
  i1542.m_Stiffness = i1543[4]
  return i1542
}

Deserializers["UnityEngine.JointAngleLimits2D"] = function (request, data, root) {
  var i1544 = root || request.c( 'UnityEngine.JointAngleLimits2D' )
  var i1545 = data
  i1544.m_LowerAngle = i1545[0]
  i1544.m_UpperAngle = i1545[1]
  return i1544
}

Deserializers["UnityEngine.JointMotor2D"] = function (request, data, root) {
  var i1546 = root || request.c( 'UnityEngine.JointMotor2D' )
  var i1547 = data
  i1546.m_MotorSpeed = i1547[0]
  i1546.m_MaximumMotorTorque = i1547[1]
  return i1546
}

Deserializers["UnityEngine.JointSuspension2D"] = function (request, data, root) {
  var i1548 = root || request.c( 'UnityEngine.JointSuspension2D' )
  var i1549 = data
  i1548.m_DampingRatio = i1549[0]
  i1548.m_Frequency = i1549[1]
  i1548.m_Angle = i1549[2]
  return i1548
}

Deserializers["UnityEngine.JointTranslationLimits2D"] = function (request, data, root) {
  var i1550 = root || request.c( 'UnityEngine.JointTranslationLimits2D' )
  var i1551 = data
  i1550.m_LowerTranslation = i1551[0]
  i1550.m_UpperTranslation = i1551[1]
  return i1550
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Texture2D"] = function (request, data, root) {
  var i1552 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Texture2D' )
  var i1553 = data
  i1552.name = i1553[0]
  i1552.width = i1553[1]
  i1552.height = i1553[2]
  i1552.mipmapCount = i1553[3]
  i1552.anisoLevel = i1553[4]
  i1552.filterMode = i1553[5]
  i1552.hdr = !!i1553[6]
  i1552.format = i1553[7]
  i1552.wrapMode = i1553[8]
  i1552.alphaIsTransparency = !!i1553[9]
  i1552.alphaSource = i1553[10]
  i1552.graphicsFormat = i1553[11]
  i1552.sRGBTexture = !!i1553[12]
  i1552.desiredColorSpace = i1553[13]
  i1552.wrapU = i1553[14]
  i1552.wrapV = i1553[15]
  return i1552
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material"] = function (request, data, root) {
  var i1554 = root || new pc.UnityMaterial()
  var i1555 = data
  i1554.name = i1555[0]
  request.r(i1555[1], i1555[2], 0, i1554, 'shader')
  i1554.renderQueue = i1555[3]
  i1554.enableInstancing = !!i1555[4]
  var i1557 = i1555[5]
  var i1556 = []
  for(var i = 0; i < i1557.length; i += 1) {
    i1556.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter', i1557[i + 0]) );
  }
  i1554.floatParameters = i1556
  var i1559 = i1555[6]
  var i1558 = []
  for(var i = 0; i < i1559.length; i += 1) {
    i1558.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter', i1559[i + 0]) );
  }
  i1554.colorParameters = i1558
  var i1561 = i1555[7]
  var i1560 = []
  for(var i = 0; i < i1561.length; i += 1) {
    i1560.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter', i1561[i + 0]) );
  }
  i1554.vectorParameters = i1560
  var i1563 = i1555[8]
  var i1562 = []
  for(var i = 0; i < i1563.length; i += 1) {
    i1562.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter', i1563[i + 0]) );
  }
  i1554.textureParameters = i1562
  var i1565 = i1555[9]
  var i1564 = []
  for(var i = 0; i < i1565.length; i += 1) {
    i1564.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag', i1565[i + 0]) );
  }
  i1554.materialFlags = i1564
  return i1554
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter"] = function (request, data, root) {
  var i1568 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter' )
  var i1569 = data
  i1568.name = i1569[0]
  i1568.value = i1569[1]
  return i1568
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter"] = function (request, data, root) {
  var i1572 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter' )
  var i1573 = data
  i1572.name = i1573[0]
  i1572.value = new pc.Color(i1573[1], i1573[2], i1573[3], i1573[4])
  return i1572
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter"] = function (request, data, root) {
  var i1576 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter' )
  var i1577 = data
  i1576.name = i1577[0]
  i1576.value = new pc.Vec4( i1577[1], i1577[2], i1577[3], i1577[4] )
  return i1576
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter"] = function (request, data, root) {
  var i1580 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter' )
  var i1581 = data
  i1580.name = i1581[0]
  request.r(i1581[1], i1581[2], 0, i1580, 'value')
  return i1580
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag"] = function (request, data, root) {
  var i1584 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag' )
  var i1585 = data
  i1584.name = i1585[0]
  i1584.enabled = !!i1585[1]
  return i1584
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.RectTransform"] = function (request, data, root) {
  var i1586 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.RectTransform' )
  var i1587 = data
  i1586.pivot = new pc.Vec2( i1587[0], i1587[1] )
  i1586.anchorMin = new pc.Vec2( i1587[2], i1587[3] )
  i1586.anchorMax = new pc.Vec2( i1587[4], i1587[5] )
  i1586.sizeDelta = new pc.Vec2( i1587[6], i1587[7] )
  i1586.anchoredPosition3D = new pc.Vec3( i1587[8], i1587[9], i1587[10] )
  i1586.rotation = new pc.Quat(i1587[11], i1587[12], i1587[13], i1587[14])
  i1586.scale = new pc.Vec3( i1587[15], i1587[16], i1587[17] )
  return i1586
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer"] = function (request, data, root) {
  var i1588 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer' )
  var i1589 = data
  i1588.cullTransparentMesh = !!i1589[0]
  return i1588
}

Deserializers["UnityEngine.UI.Image"] = function (request, data, root) {
  var i1590 = root || request.c( 'UnityEngine.UI.Image' )
  var i1591 = data
  request.r(i1591[0], i1591[1], 0, i1590, 'm_Sprite')
  i1590.m_Type = i1591[2]
  i1590.m_PreserveAspect = !!i1591[3]
  i1590.m_FillCenter = !!i1591[4]
  i1590.m_FillMethod = i1591[5]
  i1590.m_FillAmount = i1591[6]
  i1590.m_FillClockwise = !!i1591[7]
  i1590.m_FillOrigin = i1591[8]
  i1590.m_UseSpriteMesh = !!i1591[9]
  i1590.m_PixelsPerUnitMultiplier = i1591[10]
  request.r(i1591[11], i1591[12], 0, i1590, 'm_Material')
  i1590.m_Maskable = !!i1591[13]
  i1590.m_Color = new pc.Color(i1591[14], i1591[15], i1591[16], i1591[17])
  i1590.m_RaycastTarget = !!i1591[18]
  i1590.m_RaycastPadding = new pc.Vec4( i1591[19], i1591[20], i1591[21], i1591[22] )
  return i1590
}

Deserializers["PanelLock"] = function (request, data, root) {
  var i1592 = root || request.c( 'PanelLock' )
  var i1593 = data
  i1592.isDestroyOnClose = !!i1593[0]
  return i1592
}

Deserializers["UIPanelSlider"] = function (request, data, root) {
  var i1594 = root || request.c( 'UIPanelSlider' )
  var i1595 = data
  request.r(i1595[0], i1595[1], 0, i1594, 'rect')
  i1594.duration = i1595[2]
  return i1594
}

Deserializers["UnityEngine.UI.Text"] = function (request, data, root) {
  var i1596 = root || request.c( 'UnityEngine.UI.Text' )
  var i1597 = data
  i1596.m_FontData = request.d('UnityEngine.UI.FontData', i1597[0], i1596.m_FontData)
  i1596.m_Text = i1597[1]
  request.r(i1597[2], i1597[3], 0, i1596, 'm_Material')
  i1596.m_Maskable = !!i1597[4]
  i1596.m_Color = new pc.Color(i1597[5], i1597[6], i1597[7], i1597[8])
  i1596.m_RaycastTarget = !!i1597[9]
  i1596.m_RaycastPadding = new pc.Vec4( i1597[10], i1597[11], i1597[12], i1597[13] )
  return i1596
}

Deserializers["UnityEngine.UI.FontData"] = function (request, data, root) {
  var i1598 = root || request.c( 'UnityEngine.UI.FontData' )
  var i1599 = data
  request.r(i1599[0], i1599[1], 0, i1598, 'm_Font')
  i1598.m_FontSize = i1599[2]
  i1598.m_FontStyle = i1599[3]
  i1598.m_BestFit = !!i1599[4]
  i1598.m_MinSize = i1599[5]
  i1598.m_MaxSize = i1599[6]
  i1598.m_Alignment = i1599[7]
  i1598.m_AlignByGeometry = !!i1599[8]
  i1598.m_RichText = !!i1599[9]
  i1598.m_HorizontalOverflow = i1599[10]
  i1598.m_VerticalOverflow = i1599[11]
  i1598.m_LineSpacing = i1599[12]
  return i1598
}

Deserializers["UnityEngine.UI.Outline"] = function (request, data, root) {
  var i1600 = root || request.c( 'UnityEngine.UI.Outline' )
  var i1601 = data
  i1600.m_EffectColor = new pc.Color(i1601[0], i1601[1], i1601[2], i1601[3])
  i1600.m_EffectDistance = new pc.Vec2( i1601[4], i1601[5] )
  i1600.m_UseGraphicAlpha = !!i1601[6]
  return i1600
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.GameObject"] = function (request, data, root) {
  var i1602 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.GameObject' )
  var i1603 = data
  i1602.name = i1603[0]
  i1602.tagId = i1603[1]
  i1602.enabled = !!i1603[2]
  i1602.isStatic = !!i1603[3]
  i1602.layer = i1603[4]
  return i1602
}

Deserializers["PanelHome"] = function (request, data, root) {
  var i1604 = root || request.c( 'PanelHome' )
  var i1605 = data
  request.r(i1605[0], i1605[1], 0, i1604, 'content')
  request.r(i1605[2], i1605[3], 0, i1604, 'itemPrefab')
  request.r(i1605[4], i1605[5], 0, i1604, 'playButton')
  i1604.showNextCount = i1605[6]
  i1604.isDestroyOnClose = !!i1605[7]
  return i1604
}

Deserializers["Spine.Unity.SkeletonGraphic"] = function (request, data, root) {
  var i1606 = root || request.c( 'Spine.Unity.SkeletonGraphic' )
  var i1607 = data
  request.r(i1607[0], i1607[1], 0, i1606, 'skeletonDataAsset')
  i1606.initialSkinName = i1607[2]
  i1606.initialFlipX = !!i1607[3]
  i1606.initialFlipY = !!i1607[4]
  i1606.startingAnimation = i1607[5]
  i1606.startingLoop = !!i1607[6]
  i1606.timeScale = i1607[7]
  i1606.freeze = !!i1607[8]
  i1606.updateWhenInvisible = i1607[9]
  i1606.unscaledTime = !!i1607[10]
  i1606.allowMultipleCanvasRenderers = !!i1607[11]
  var i1609 = i1607[12]
  var i1608 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.CanvasRenderer')))
  for(var i = 0; i < i1609.length; i += 2) {
  request.r(i1609[i + 0], i1609[i + 1], 1, i1608, '')
  }
  i1606.canvasRenderers = i1608
  i1606.enableSeparatorSlots = !!i1607[13]
  i1606.updateSeparatorPartLocation = !!i1607[14]
  var i1611 = i1607[15]
  var i1610 = []
  for(var i = 0; i < i1611.length; i += 1) {
    i1610.push( i1611[i + 0] );
  }
  i1606.separatorSlotNames = i1610
  var i1613 = i1607[16]
  var i1612 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Transform')))
  for(var i = 0; i < i1613.length; i += 2) {
  request.r(i1613[i + 0], i1613[i + 1], 1, i1612, '')
  }
  i1606.separatorParts = i1612
  i1606.meshGenerator = request.d('Spine.Unity.MeshGenerator', i1607[17], i1606.meshGenerator)
  request.r(i1607[18], i1607[19], 0, i1606, 'm_Material')
  i1606.m_Maskable = !!i1607[20]
  i1606.m_Color = new pc.Color(i1607[21], i1607[22], i1607[23], i1607[24])
  i1606.m_RaycastTarget = !!i1607[25]
  i1606.m_RaycastPadding = new pc.Vec4( i1607[26], i1607[27], i1607[28], i1607[29] )
  return i1606
}

Deserializers["Spine.Unity.MeshGenerator"] = function (request, data, root) {
  var i1620 = root || request.c( 'Spine.Unity.MeshGenerator' )
  var i1621 = data
  i1620.settings = request.d('Spine.Unity.MeshGenerator+Settings', i1621[0], i1620.settings)
  return i1620
}

Deserializers["Spine.Unity.MeshGenerator+Settings"] = function (request, data, root) {
  var i1622 = root || request.c( 'Spine.Unity.MeshGenerator+Settings' )
  var i1623 = data
  i1622.useClipping = !!i1623[0]
  i1622.zSpacing = i1623[1]
  i1622.pmaVertexColors = !!i1623[2]
  i1622.tintBlack = !!i1623[3]
  i1622.canvasGroupTintBlack = !!i1623[4]
  i1622.calculateTangents = !!i1623[5]
  i1622.addNormals = !!i1623[6]
  i1622.immutableTriangles = !!i1623[7]
  return i1622
}

Deserializers["UnityEngine.UI.Button"] = function (request, data, root) {
  var i1624 = root || request.c( 'UnityEngine.UI.Button' )
  var i1625 = data
  i1624.m_OnClick = request.d('UnityEngine.UI.Button+ButtonClickedEvent', i1625[0], i1624.m_OnClick)
  i1624.m_Navigation = request.d('UnityEngine.UI.Navigation', i1625[1], i1624.m_Navigation)
  i1624.m_Transition = i1625[2]
  i1624.m_Colors = request.d('UnityEngine.UI.ColorBlock', i1625[3], i1624.m_Colors)
  i1624.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i1625[4], i1624.m_SpriteState)
  i1624.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i1625[5], i1624.m_AnimationTriggers)
  i1624.m_Interactable = !!i1625[6]
  request.r(i1625[7], i1625[8], 0, i1624, 'm_TargetGraphic')
  return i1624
}

Deserializers["UnityEngine.UI.Button+ButtonClickedEvent"] = function (request, data, root) {
  var i1626 = root || request.c( 'UnityEngine.UI.Button+ButtonClickedEvent' )
  var i1627 = data
  i1626.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i1627[0], i1626.m_PersistentCalls)
  return i1626
}

Deserializers["UnityEngine.Events.PersistentCallGroup"] = function (request, data, root) {
  var i1628 = root || request.c( 'UnityEngine.Events.PersistentCallGroup' )
  var i1629 = data
  var i1631 = i1629[0]
  var i1630 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Events.PersistentCall')))
  for(var i = 0; i < i1631.length; i += 1) {
    i1630.add(request.d('UnityEngine.Events.PersistentCall', i1631[i + 0]));
  }
  i1628.m_Calls = i1630
  return i1628
}

Deserializers["UnityEngine.Events.PersistentCall"] = function (request, data, root) {
  var i1634 = root || request.c( 'UnityEngine.Events.PersistentCall' )
  var i1635 = data
  request.r(i1635[0], i1635[1], 0, i1634, 'm_Target')
  i1634.m_TargetAssemblyTypeName = i1635[2]
  i1634.m_MethodName = i1635[3]
  i1634.m_Mode = i1635[4]
  i1634.m_Arguments = request.d('UnityEngine.Events.ArgumentCache', i1635[5], i1634.m_Arguments)
  i1634.m_CallState = i1635[6]
  return i1634
}

Deserializers["UnityEngine.Events.ArgumentCache"] = function (request, data, root) {
  var i1636 = root || request.c( 'UnityEngine.Events.ArgumentCache' )
  var i1637 = data
  request.r(i1637[0], i1637[1], 0, i1636, 'm_ObjectArgument')
  i1636.m_ObjectArgumentAssemblyTypeName = i1637[2]
  i1636.m_IntArgument = i1637[3]
  i1636.m_FloatArgument = i1637[4]
  i1636.m_StringArgument = i1637[5]
  i1636.m_BoolArgument = !!i1637[6]
  return i1636
}

Deserializers["UnityEngine.UI.Navigation"] = function (request, data, root) {
  var i1638 = root || request.c( 'UnityEngine.UI.Navigation' )
  var i1639 = data
  i1638.m_Mode = i1639[0]
  i1638.m_WrapAround = !!i1639[1]
  request.r(i1639[2], i1639[3], 0, i1638, 'm_SelectOnUp')
  request.r(i1639[4], i1639[5], 0, i1638, 'm_SelectOnDown')
  request.r(i1639[6], i1639[7], 0, i1638, 'm_SelectOnLeft')
  request.r(i1639[8], i1639[9], 0, i1638, 'm_SelectOnRight')
  return i1638
}

Deserializers["UnityEngine.UI.ColorBlock"] = function (request, data, root) {
  var i1640 = root || request.c( 'UnityEngine.UI.ColorBlock' )
  var i1641 = data
  i1640.m_NormalColor = new pc.Color(i1641[0], i1641[1], i1641[2], i1641[3])
  i1640.m_HighlightedColor = new pc.Color(i1641[4], i1641[5], i1641[6], i1641[7])
  i1640.m_PressedColor = new pc.Color(i1641[8], i1641[9], i1641[10], i1641[11])
  i1640.m_SelectedColor = new pc.Color(i1641[12], i1641[13], i1641[14], i1641[15])
  i1640.m_DisabledColor = new pc.Color(i1641[16], i1641[17], i1641[18], i1641[19])
  i1640.m_ColorMultiplier = i1641[20]
  i1640.m_FadeDuration = i1641[21]
  return i1640
}

Deserializers["UnityEngine.UI.SpriteState"] = function (request, data, root) {
  var i1642 = root || request.c( 'UnityEngine.UI.SpriteState' )
  var i1643 = data
  request.r(i1643[0], i1643[1], 0, i1642, 'm_HighlightedSprite')
  request.r(i1643[2], i1643[3], 0, i1642, 'm_PressedSprite')
  request.r(i1643[4], i1643[5], 0, i1642, 'm_SelectedSprite')
  request.r(i1643[6], i1643[7], 0, i1642, 'm_DisabledSprite')
  return i1642
}

Deserializers["UnityEngine.UI.AnimationTriggers"] = function (request, data, root) {
  var i1644 = root || request.c( 'UnityEngine.UI.AnimationTriggers' )
  var i1645 = data
  i1644.m_NormalTrigger = i1645[0]
  i1644.m_HighlightedTrigger = i1645[1]
  i1644.m_PressedTrigger = i1645[2]
  i1644.m_SelectedTrigger = i1645[3]
  i1644.m_DisabledTrigger = i1645[4]
  return i1644
}

Deserializers["UnityEngine.UI.ScrollRect"] = function (request, data, root) {
  var i1646 = root || request.c( 'UnityEngine.UI.ScrollRect' )
  var i1647 = data
  request.r(i1647[0], i1647[1], 0, i1646, 'm_Content')
  i1646.m_Horizontal = !!i1647[2]
  i1646.m_Vertical = !!i1647[3]
  i1646.m_MovementType = i1647[4]
  i1646.m_Elasticity = i1647[5]
  i1646.m_Inertia = !!i1647[6]
  i1646.m_DecelerationRate = i1647[7]
  i1646.m_ScrollSensitivity = i1647[8]
  request.r(i1647[9], i1647[10], 0, i1646, 'm_Viewport')
  request.r(i1647[11], i1647[12], 0, i1646, 'm_HorizontalScrollbar')
  request.r(i1647[13], i1647[14], 0, i1646, 'm_VerticalScrollbar')
  i1646.m_HorizontalScrollbarVisibility = i1647[15]
  i1646.m_VerticalScrollbarVisibility = i1647[16]
  i1646.m_HorizontalScrollbarSpacing = i1647[17]
  i1646.m_VerticalScrollbarSpacing = i1647[18]
  i1646.m_OnValueChanged = request.d('UnityEngine.UI.ScrollRect+ScrollRectEvent', i1647[19], i1646.m_OnValueChanged)
  return i1646
}

Deserializers["UnityEngine.UI.ScrollRect+ScrollRectEvent"] = function (request, data, root) {
  var i1648 = root || request.c( 'UnityEngine.UI.ScrollRect+ScrollRectEvent' )
  var i1649 = data
  i1648.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i1649[0], i1648.m_PersistentCalls)
  return i1648
}

Deserializers["UnityEngine.UI.Mask"] = function (request, data, root) {
  var i1650 = root || request.c( 'UnityEngine.UI.Mask' )
  var i1651 = data
  i1650.m_ShowMaskGraphic = !!i1651[0]
  return i1650
}

Deserializers["UnityEngine.UI.VerticalLayoutGroup"] = function (request, data, root) {
  var i1652 = root || request.c( 'UnityEngine.UI.VerticalLayoutGroup' )
  var i1653 = data
  i1652.m_Spacing = i1653[0]
  i1652.m_ChildForceExpandWidth = !!i1653[1]
  i1652.m_ChildForceExpandHeight = !!i1653[2]
  i1652.m_ChildControlWidth = !!i1653[3]
  i1652.m_ChildControlHeight = !!i1653[4]
  i1652.m_ChildScaleWidth = !!i1653[5]
  i1652.m_ChildScaleHeight = !!i1653[6]
  i1652.m_ReverseArrangement = !!i1653[7]
  i1652.m_Padding = UnityEngine.RectOffset.FromPaddings(i1653[8], i1653[9], i1653[10], i1653[11])
  i1652.m_ChildAlignment = i1653[12]
  return i1652
}

Deserializers["UnityEngine.UI.ContentSizeFitter"] = function (request, data, root) {
  var i1654 = root || request.c( 'UnityEngine.UI.ContentSizeFitter' )
  var i1655 = data
  i1654.m_HorizontalFit = i1655[0]
  i1654.m_VerticalFit = i1655[1]
  return i1654
}

Deserializers["HomeLevelItemUI"] = function (request, data, root) {
  var i1656 = root || request.c( 'HomeLevelItemUI' )
  var i1657 = data
  request.r(i1657[0], i1657[1], 0, i1656, 'bubble')
  request.r(i1657[2], i1657[3], 0, i1656, 'levelText')
  request.r(i1657[4], i1657[5], 0, i1656, 'normalSprite')
  request.r(i1657[6], i1657[7], 0, i1656, 'currentSprite')
  i1656.normalColor = new pc.Color(i1657[8], i1657[9], i1657[10], i1657[11])
  i1656.currentColor = new pc.Color(i1657[12], i1657[13], i1657[14], i1657[15])
  return i1656
}

Deserializers["PanelCalendar"] = function (request, data, root) {
  var i1658 = root || request.c( 'PanelCalendar' )
  var i1659 = data
  var i1661 = i1659[0]
  var i1660 = []
  for(var i = 0; i < i1661.length; i += 2) {
  request.r(i1661[i + 0], i1661[i + 1], 2, i1660, '')
  }
  i1658.weeks = i1660
  request.r(i1659[1], i1659[2], 0, i1658, 'MonthAndYear')
  i1658.currDate = request.d('System.DateTime', i1659[3], i1658.currDate)
  i1658.futureAlpha = i1659[4]
  request.r(i1659[5], i1659[6], 0, i1658, 'prevMonthBtn')
  request.r(i1659[7], i1659[8], 0, i1658, 'nextMonthBtn')
  request.r(i1659[9], i1659[10], 0, i1658, 'playBtn')
  request.r(i1659[11], i1659[12], 0, i1658, 'monthPercentText')
  request.r(i1659[13], i1659[14], 0, i1658, 'monthFillImage')
  request.r(i1659[15], i1659[16], 0, i1658, 'monthlyArt')
  request.r(i1659[17], i1659[18], 0, i1658, 'monthBaseImage')
  request.r(i1659[19], i1659[20], 0, i1658, 'monthArtImage')
  request.r(i1659[21], i1659[22], 0, i1658, 'lockObjectAtLevel20')
  i1658.lockAtLevel = i1659[23]
  i1658.isDestroyOnClose = !!i1659[24]
  return i1658
}

Deserializers["System.DateTime"] = function (request, data, root) {
  var i1664 = root || request.c( 'System.DateTime' )
  var i1665 = data
  return i1664
}

Deserializers["UnityEngine.UI.HorizontalLayoutGroup"] = function (request, data, root) {
  var i1666 = root || request.c( 'UnityEngine.UI.HorizontalLayoutGroup' )
  var i1667 = data
  i1666.m_Spacing = i1667[0]
  i1666.m_ChildForceExpandWidth = !!i1667[1]
  i1666.m_ChildForceExpandHeight = !!i1667[2]
  i1666.m_ChildControlWidth = !!i1667[3]
  i1666.m_ChildControlHeight = !!i1667[4]
  i1666.m_ChildScaleWidth = !!i1667[5]
  i1666.m_ChildScaleHeight = !!i1667[6]
  i1666.m_ReverseArrangement = !!i1667[7]
  i1666.m_Padding = UnityEngine.RectOffset.FromPaddings(i1667[8], i1667[9], i1667[10], i1667[11])
  i1666.m_ChildAlignment = i1667[12]
  return i1666
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Transform"] = function (request, data, root) {
  var i1668 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Transform' )
  var i1669 = data
  i1668.position = new pc.Vec3( i1669[0], i1669[1], i1669[2] )
  i1668.scale = new pc.Vec3( i1669[3], i1669[4], i1669[5] )
  i1668.rotation = new pc.Quat(i1669[6], i1669[7], i1669[8], i1669[9])
  return i1668
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshFilter"] = function (request, data, root) {
  var i1670 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshFilter' )
  var i1671 = data
  request.r(i1671[0], i1671[1], 0, i1670, 'sharedMesh')
  return i1670
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshRenderer"] = function (request, data, root) {
  var i1672 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshRenderer' )
  var i1673 = data
  request.r(i1673[0], i1673[1], 0, i1672, 'additionalVertexStreams')
  i1672.enabled = !!i1673[2]
  request.r(i1673[3], i1673[4], 0, i1672, 'sharedMaterial')
  var i1675 = i1673[5]
  var i1674 = []
  for(var i = 0; i < i1675.length; i += 2) {
  request.r(i1675[i + 0], i1675[i + 1], 2, i1674, '')
  }
  i1672.sharedMaterials = i1674
  i1672.receiveShadows = !!i1673[6]
  i1672.shadowCastingMode = i1673[7]
  i1672.sortingLayerID = i1673[8]
  i1672.sortingOrder = i1673[9]
  i1672.lightmapIndex = i1673[10]
  i1672.lightmapSceneIndex = i1673[11]
  i1672.lightmapScaleOffset = new pc.Vec4( i1673[12], i1673[13], i1673[14], i1673[15] )
  i1672.lightProbeUsage = i1673[16]
  i1672.reflectionProbeUsage = i1673[17]
  return i1672
}

Deserializers["Spine.Unity.SkeletonAnimation"] = function (request, data, root) {
  var i1678 = root || request.c( 'Spine.Unity.SkeletonAnimation' )
  var i1679 = data
  i1678.loop = !!i1679[0]
  i1678.timeScale = i1679[1]
  request.r(i1679[2], i1679[3], 0, i1678, 'skeletonDataAsset')
  i1678.initialSkinName = i1679[4]
  i1678.initialFlipX = !!i1679[5]
  i1678.initialFlipY = !!i1679[6]
  i1678.updateWhenInvisible = i1679[7]
  i1678.zSpacing = i1679[8]
  i1678.useClipping = !!i1679[9]
  i1678.immutableTriangles = !!i1679[10]
  i1678.pmaVertexColors = !!i1679[11]
  i1678.clearStateOnDisable = !!i1679[12]
  i1678.tintBlack = !!i1679[13]
  i1678.singleSubmesh = !!i1679[14]
  i1678.fixDrawOrder = !!i1679[15]
  i1678.addNormals = !!i1679[16]
  i1678.calculateTangents = !!i1679[17]
  i1678.maskInteraction = i1679[18]
  i1678.maskMaterials = request.d('Spine.Unity.SkeletonRenderer+SpriteMaskInteractionMaterials', i1679[19], i1678.maskMaterials)
  i1678.disableRenderingOnOverride = !!i1679[20]
  i1678._animationName = i1679[21]
  var i1681 = i1679[22]
  var i1680 = []
  for(var i = 0; i < i1681.length; i += 1) {
    i1680.push( i1681[i + 0] );
  }
  i1678.separatorSlotNames = i1680
  return i1678
}

Deserializers["Spine.Unity.SkeletonRenderer+SpriteMaskInteractionMaterials"] = function (request, data, root) {
  var i1682 = root || request.c( 'Spine.Unity.SkeletonRenderer+SpriteMaskInteractionMaterials' )
  var i1683 = data
  var i1685 = i1683[0]
  var i1684 = []
  for(var i = 0; i < i1685.length; i += 2) {
  request.r(i1685[i + 0], i1685[i + 1], 2, i1684, '')
  }
  i1682.materialsMaskDisabled = i1684
  var i1687 = i1683[1]
  var i1686 = []
  for(var i = 0; i < i1687.length; i += 2) {
  request.r(i1687[i + 0], i1687[i + 1], 2, i1686, '')
  }
  i1682.materialsInsideMask = i1686
  var i1689 = i1683[2]
  var i1688 = []
  for(var i = 0; i < i1689.length; i += 2) {
  request.r(i1689[i + 0], i1689[i + 1], 2, i1688, '')
  }
  i1682.materialsOutsideMask = i1688
  return i1682
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh"] = function (request, data, root) {
  var i1690 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh' )
  var i1691 = data
  i1690.name = i1691[0]
  i1690.halfPrecision = !!i1691[1]
  i1690.useSimplification = !!i1691[2]
  i1690.useUInt32IndexFormat = !!i1691[3]
  i1690.vertexCount = i1691[4]
  i1690.aabb = i1691[5]
  var i1693 = i1691[6]
  var i1692 = []
  for(var i = 0; i < i1693.length; i += 1) {
    i1692.push( !!i1693[i + 0] );
  }
  i1690.streams = i1692
  i1690.vertices = i1691[7]
  var i1695 = i1691[8]
  var i1694 = []
  for(var i = 0; i < i1695.length; i += 1) {
    i1694.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh', i1695[i + 0]) );
  }
  i1690.subMeshes = i1694
  var i1697 = i1691[9]
  var i1696 = []
  for(var i = 0; i < i1697.length; i += 16) {
    i1696.push( new pc.Mat4().setData(i1697[i + 0], i1697[i + 1], i1697[i + 2], i1697[i + 3],  i1697[i + 4], i1697[i + 5], i1697[i + 6], i1697[i + 7],  i1697[i + 8], i1697[i + 9], i1697[i + 10], i1697[i + 11],  i1697[i + 12], i1697[i + 13], i1697[i + 14], i1697[i + 15]) );
  }
  i1690.bindposes = i1696
  var i1699 = i1691[10]
  var i1698 = []
  for(var i = 0; i < i1699.length; i += 1) {
    i1698.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape', i1699[i + 0]) );
  }
  i1690.blendShapes = i1698
  return i1690
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh"] = function (request, data, root) {
  var i1704 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh' )
  var i1705 = data
  i1704.triangles = i1705[0]
  return i1704
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape"] = function (request, data, root) {
  var i1710 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape' )
  var i1711 = data
  i1710.name = i1711[0]
  var i1713 = i1711[1]
  var i1712 = []
  for(var i = 0; i < i1713.length; i += 1) {
    i1712.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame', i1713[i + 0]) );
  }
  i1710.frames = i1712
  return i1710
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.Scene"] = function (request, data, root) {
  var i1714 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.Scene' )
  var i1715 = data
  i1714.name = i1715[0]
  i1714.index = i1715[1]
  i1714.startup = !!i1715[2]
  return i1714
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Camera"] = function (request, data, root) {
  var i1716 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Camera' )
  var i1717 = data
  i1716.aspect = i1717[0]
  i1716.orthographic = !!i1717[1]
  i1716.orthographicSize = i1717[2]
  i1716.backgroundColor = new pc.Color(i1717[3], i1717[4], i1717[5], i1717[6])
  i1716.nearClipPlane = i1717[7]
  i1716.farClipPlane = i1717[8]
  i1716.fieldOfView = i1717[9]
  i1716.depth = i1717[10]
  i1716.clearFlags = i1717[11]
  i1716.cullingMask = i1717[12]
  i1716.rect = i1717[13]
  request.r(i1717[14], i1717[15], 0, i1716, 'targetTexture')
  i1716.usePhysicalProperties = !!i1717[16]
  i1716.focalLength = i1717[17]
  i1716.sensorSize = new pc.Vec2( i1717[18], i1717[19] )
  i1716.lensShift = new pc.Vec2( i1717[20], i1717[21] )
  i1716.gateFit = i1717[22]
  i1716.commandBufferCount = i1717[23]
  i1716.cameraType = i1717[24]
  i1716.enabled = !!i1717[25]
  return i1716
}

Deserializers["CameraZoomController"] = function (request, data, root) {
  var i1718 = root || request.c( 'CameraZoomController' )
  var i1719 = data
  request.r(i1719[0], i1719[1], 0, i1718, 'cam')
  i1718.paddingWorld = i1719[2]
  i1718.gameplaySize = i1719[3]
  i1718.playOverviewSize = i1719[4]
  i1718.playCenterSize = i1719[5]
  i1718.overviewMin = i1719[6]
  i1718.overviewMax = i1719[7]
  i1718.overviewDuration = i1719[8]
  i1718.overviewHoldSeconds = i1719[9]
  i1718.duration = i1719[10]
  i1718.ease = new pc.AnimationCurve( { keys_flow: i1719[11] } )
  i1718.captureOriginOnFirstUse = !!i1719[12]
  i1718.returnDelay = i1719[13]
  i1718.returnDuration = i1719[14]
  i1718.returnEase = new pc.AnimationCurve( { keys_flow: i1719[15] } )
  return i1718
}

Deserializers["BoardPanController"] = function (request, data, root) {
  var i1720 = root || request.c( 'BoardPanController' )
  var i1721 = data
  i1720.enablePan = !!i1721[0]
  i1720.maxOffset = new pc.Vec2( i1721[1], i1721[2] )
  i1720.follow = i1721[3]
  i1720.inertia = i1721[4]
  request.r(i1721[5], i1721[6], 0, i1720, 'cam')
  i1720.dragStartThresholdPx = i1721[7]
  i1720.blockPanMask = UnityEngine.LayerMask.FromIntegerValue( i1721[8] )
  i1720.enableZoom = !!i1721[9]
  i1720.zoomSpeedMouse = i1721[10]
  i1720.zoomSpeedPinch = i1721[11]
  i1720.zoomLerp = i1721[12]
  i1720.fitMargin = i1721[13]
  i1720.maxZoomInMultiplier = i1721[14]
  return i1720
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystem"] = function (request, data, root) {
  var i1722 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystem' )
  var i1723 = data
  i1722.main = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule', i1723[0], i1722.main)
  i1722.colorBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule', i1723[1], i1722.colorBySpeed)
  i1722.colorOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule', i1723[2], i1722.colorOverLifetime)
  i1722.emission = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule', i1723[3], i1722.emission)
  i1722.rotationBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule', i1723[4], i1722.rotationBySpeed)
  i1722.rotationOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule', i1723[5], i1722.rotationOverLifetime)
  i1722.shape = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule', i1723[6], i1722.shape)
  i1722.sizeBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule', i1723[7], i1722.sizeBySpeed)
  i1722.sizeOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule', i1723[8], i1722.sizeOverLifetime)
  i1722.textureSheetAnimation = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule', i1723[9], i1722.textureSheetAnimation)
  i1722.velocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule', i1723[10], i1722.velocityOverLifetime)
  i1722.noise = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule', i1723[11], i1722.noise)
  i1722.inheritVelocity = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule', i1723[12], i1722.inheritVelocity)
  i1722.forceOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule', i1723[13], i1722.forceOverLifetime)
  i1722.limitVelocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule', i1723[14], i1722.limitVelocityOverLifetime)
  i1722.useAutoRandomSeed = !!i1723[15]
  i1722.randomSeed = i1723[16]
  return i1722
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule"] = function (request, data, root) {
  var i1724 = root || new pc.ParticleSystemMain()
  var i1725 = data
  i1724.duration = i1725[0]
  i1724.loop = !!i1725[1]
  i1724.prewarm = !!i1725[2]
  i1724.startDelay = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1725[3], i1724.startDelay)
  i1724.startLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1725[4], i1724.startLifetime)
  i1724.startSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1725[5], i1724.startSpeed)
  i1724.startSize3D = !!i1725[6]
  i1724.startSizeX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1725[7], i1724.startSizeX)
  i1724.startSizeY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1725[8], i1724.startSizeY)
  i1724.startSizeZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1725[9], i1724.startSizeZ)
  i1724.startRotation3D = !!i1725[10]
  i1724.startRotationX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1725[11], i1724.startRotationX)
  i1724.startRotationY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1725[12], i1724.startRotationY)
  i1724.startRotationZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1725[13], i1724.startRotationZ)
  i1724.startColor = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i1725[14], i1724.startColor)
  i1724.gravityModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1725[15], i1724.gravityModifier)
  i1724.simulationSpace = i1725[16]
  request.r(i1725[17], i1725[18], 0, i1724, 'customSimulationSpace')
  i1724.simulationSpeed = i1725[19]
  i1724.useUnscaledTime = !!i1725[20]
  i1724.scalingMode = i1725[21]
  i1724.playOnAwake = !!i1725[22]
  i1724.maxParticles = i1725[23]
  i1724.emitterVelocityMode = i1725[24]
  i1724.stopAction = i1725[25]
  return i1724
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve"] = function (request, data, root) {
  var i1726 = root || new pc.MinMaxCurve()
  var i1727 = data
  i1726.mode = i1727[0]
  i1726.curveMin = new pc.AnimationCurve( { keys_flow: i1727[1] } )
  i1726.curveMax = new pc.AnimationCurve( { keys_flow: i1727[2] } )
  i1726.curveMultiplier = i1727[3]
  i1726.constantMin = i1727[4]
  i1726.constantMax = i1727[5]
  return i1726
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient"] = function (request, data, root) {
  var i1728 = root || new pc.MinMaxGradient()
  var i1729 = data
  i1728.mode = i1729[0]
  i1728.gradientMin = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i1729[1], i1728.gradientMin)
  i1728.gradientMax = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i1729[2], i1728.gradientMax)
  i1728.colorMin = new pc.Color(i1729[3], i1729[4], i1729[5], i1729[6])
  i1728.colorMax = new pc.Color(i1729[7], i1729[8], i1729[9], i1729[10])
  return i1728
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient"] = function (request, data, root) {
  var i1730 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient' )
  var i1731 = data
  i1730.mode = i1731[0]
  var i1733 = i1731[1]
  var i1732 = []
  for(var i = 0; i < i1733.length; i += 1) {
    i1732.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey', i1733[i + 0]) );
  }
  i1730.colorKeys = i1732
  var i1735 = i1731[2]
  var i1734 = []
  for(var i = 0; i < i1735.length; i += 1) {
    i1734.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey', i1735[i + 0]) );
  }
  i1730.alphaKeys = i1734
  return i1730
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey"] = function (request, data, root) {
  var i1738 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey' )
  var i1739 = data
  i1738.color = new pc.Color(i1739[0], i1739[1], i1739[2], i1739[3])
  i1738.time = i1739[4]
  return i1738
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey"] = function (request, data, root) {
  var i1742 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey' )
  var i1743 = data
  i1742.alpha = i1743[0]
  i1742.time = i1743[1]
  return i1742
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule"] = function (request, data, root) {
  var i1744 = root || new pc.ParticleSystemColorBySpeed()
  var i1745 = data
  i1744.enabled = !!i1745[0]
  i1744.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i1745[1], i1744.color)
  i1744.range = new pc.Vec2( i1745[2], i1745[3] )
  return i1744
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule"] = function (request, data, root) {
  var i1746 = root || new pc.ParticleSystemColorOverLifetime()
  var i1747 = data
  i1746.enabled = !!i1747[0]
  i1746.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i1747[1], i1746.color)
  return i1746
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule"] = function (request, data, root) {
  var i1748 = root || new pc.ParticleSystemEmitter()
  var i1749 = data
  i1748.enabled = !!i1749[0]
  i1748.rateOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1749[1], i1748.rateOverTime)
  i1748.rateOverDistance = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1749[2], i1748.rateOverDistance)
  var i1751 = i1749[3]
  var i1750 = []
  for(var i = 0; i < i1751.length; i += 1) {
    i1750.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst', i1751[i + 0]) );
  }
  i1748.bursts = i1750
  return i1748
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst"] = function (request, data, root) {
  var i1754 = root || new pc.ParticleSystemBurst()
  var i1755 = data
  i1754.count = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1755[0], i1754.count)
  i1754.cycleCount = i1755[1]
  i1754.minCount = i1755[2]
  i1754.maxCount = i1755[3]
  i1754.repeatInterval = i1755[4]
  i1754.time = i1755[5]
  return i1754
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule"] = function (request, data, root) {
  var i1756 = root || new pc.ParticleSystemRotationBySpeed()
  var i1757 = data
  i1756.enabled = !!i1757[0]
  i1756.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1757[1], i1756.x)
  i1756.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1757[2], i1756.y)
  i1756.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1757[3], i1756.z)
  i1756.separateAxes = !!i1757[4]
  i1756.range = new pc.Vec2( i1757[5], i1757[6] )
  return i1756
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule"] = function (request, data, root) {
  var i1758 = root || new pc.ParticleSystemRotationOverLifetime()
  var i1759 = data
  i1758.enabled = !!i1759[0]
  i1758.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1759[1], i1758.x)
  i1758.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1759[2], i1758.y)
  i1758.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1759[3], i1758.z)
  i1758.separateAxes = !!i1759[4]
  return i1758
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule"] = function (request, data, root) {
  var i1760 = root || new pc.ParticleSystemShape()
  var i1761 = data
  i1760.enabled = !!i1761[0]
  i1760.shapeType = i1761[1]
  i1760.randomDirectionAmount = i1761[2]
  i1760.sphericalDirectionAmount = i1761[3]
  i1760.randomPositionAmount = i1761[4]
  i1760.alignToDirection = !!i1761[5]
  i1760.radius = i1761[6]
  i1760.radiusMode = i1761[7]
  i1760.radiusSpread = i1761[8]
  i1760.radiusSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1761[9], i1760.radiusSpeed)
  i1760.radiusThickness = i1761[10]
  i1760.angle = i1761[11]
  i1760.length = i1761[12]
  i1760.boxThickness = new pc.Vec3( i1761[13], i1761[14], i1761[15] )
  i1760.meshShapeType = i1761[16]
  request.r(i1761[17], i1761[18], 0, i1760, 'mesh')
  request.r(i1761[19], i1761[20], 0, i1760, 'meshRenderer')
  request.r(i1761[21], i1761[22], 0, i1760, 'skinnedMeshRenderer')
  i1760.useMeshMaterialIndex = !!i1761[23]
  i1760.meshMaterialIndex = i1761[24]
  i1760.useMeshColors = !!i1761[25]
  i1760.normalOffset = i1761[26]
  i1760.arc = i1761[27]
  i1760.arcMode = i1761[28]
  i1760.arcSpread = i1761[29]
  i1760.arcSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1761[30], i1760.arcSpeed)
  i1760.donutRadius = i1761[31]
  i1760.position = new pc.Vec3( i1761[32], i1761[33], i1761[34] )
  i1760.rotation = new pc.Vec3( i1761[35], i1761[36], i1761[37] )
  i1760.scale = new pc.Vec3( i1761[38], i1761[39], i1761[40] )
  return i1760
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule"] = function (request, data, root) {
  var i1762 = root || new pc.ParticleSystemSizeBySpeed()
  var i1763 = data
  i1762.enabled = !!i1763[0]
  i1762.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1763[1], i1762.x)
  i1762.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1763[2], i1762.y)
  i1762.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1763[3], i1762.z)
  i1762.separateAxes = !!i1763[4]
  i1762.range = new pc.Vec2( i1763[5], i1763[6] )
  return i1762
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule"] = function (request, data, root) {
  var i1764 = root || new pc.ParticleSystemSizeOverLifetime()
  var i1765 = data
  i1764.enabled = !!i1765[0]
  i1764.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1765[1], i1764.x)
  i1764.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1765[2], i1764.y)
  i1764.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1765[3], i1764.z)
  i1764.separateAxes = !!i1765[4]
  return i1764
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule"] = function (request, data, root) {
  var i1766 = root || new pc.ParticleSystemTextureSheetAnimation()
  var i1767 = data
  i1766.enabled = !!i1767[0]
  i1766.mode = i1767[1]
  i1766.animation = i1767[2]
  i1766.numTilesX = i1767[3]
  i1766.numTilesY = i1767[4]
  i1766.useRandomRow = !!i1767[5]
  i1766.frameOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1767[6], i1766.frameOverTime)
  i1766.startFrame = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1767[7], i1766.startFrame)
  i1766.cycleCount = i1767[8]
  i1766.rowIndex = i1767[9]
  i1766.flipU = i1767[10]
  i1766.flipV = i1767[11]
  i1766.spriteCount = i1767[12]
  var i1769 = i1767[13]
  var i1768 = []
  for(var i = 0; i < i1769.length; i += 2) {
  request.r(i1769[i + 0], i1769[i + 1], 2, i1768, '')
  }
  i1766.sprites = i1768
  return i1766
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule"] = function (request, data, root) {
  var i1772 = root || new pc.ParticleSystemVelocityOverLifetime()
  var i1773 = data
  i1772.enabled = !!i1773[0]
  i1772.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1773[1], i1772.x)
  i1772.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1773[2], i1772.y)
  i1772.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1773[3], i1772.z)
  i1772.radial = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1773[4], i1772.radial)
  i1772.speedModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1773[5], i1772.speedModifier)
  i1772.space = i1773[6]
  i1772.orbitalX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1773[7], i1772.orbitalX)
  i1772.orbitalY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1773[8], i1772.orbitalY)
  i1772.orbitalZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1773[9], i1772.orbitalZ)
  i1772.orbitalOffsetX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1773[10], i1772.orbitalOffsetX)
  i1772.orbitalOffsetY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1773[11], i1772.orbitalOffsetY)
  i1772.orbitalOffsetZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1773[12], i1772.orbitalOffsetZ)
  return i1772
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule"] = function (request, data, root) {
  var i1774 = root || new pc.ParticleSystemNoise()
  var i1775 = data
  i1774.enabled = !!i1775[0]
  i1774.separateAxes = !!i1775[1]
  i1774.strengthX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1775[2], i1774.strengthX)
  i1774.strengthY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1775[3], i1774.strengthY)
  i1774.strengthZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1775[4], i1774.strengthZ)
  i1774.frequency = i1775[5]
  i1774.damping = !!i1775[6]
  i1774.octaveCount = i1775[7]
  i1774.octaveMultiplier = i1775[8]
  i1774.octaveScale = i1775[9]
  i1774.quality = i1775[10]
  i1774.scrollSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1775[11], i1774.scrollSpeed)
  i1774.scrollSpeedMultiplier = i1775[12]
  i1774.remapEnabled = !!i1775[13]
  i1774.remapX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1775[14], i1774.remapX)
  i1774.remapY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1775[15], i1774.remapY)
  i1774.remapZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1775[16], i1774.remapZ)
  i1774.positionAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1775[17], i1774.positionAmount)
  i1774.rotationAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1775[18], i1774.rotationAmount)
  i1774.sizeAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1775[19], i1774.sizeAmount)
  return i1774
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule"] = function (request, data, root) {
  var i1776 = root || new pc.ParticleSystemInheritVelocity()
  var i1777 = data
  i1776.enabled = !!i1777[0]
  i1776.mode = i1777[1]
  i1776.curve = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1777[2], i1776.curve)
  return i1776
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule"] = function (request, data, root) {
  var i1778 = root || new pc.ParticleSystemForceOverLifetime()
  var i1779 = data
  i1778.enabled = !!i1779[0]
  i1778.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1779[1], i1778.x)
  i1778.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1779[2], i1778.y)
  i1778.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1779[3], i1778.z)
  i1778.space = i1779[4]
  i1778.randomized = !!i1779[5]
  return i1778
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule"] = function (request, data, root) {
  var i1780 = root || new pc.ParticleSystemLimitVelocityOverLifetime()
  var i1781 = data
  i1780.enabled = !!i1781[0]
  i1780.limit = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1781[1], i1780.limit)
  i1780.limitX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1781[2], i1780.limitX)
  i1780.limitY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1781[3], i1780.limitY)
  i1780.limitZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1781[4], i1780.limitZ)
  i1780.dampen = i1781[5]
  i1780.separateAxes = !!i1781[6]
  i1780.space = i1781[7]
  i1780.drag = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1781[8], i1780.drag)
  i1780.multiplyDragByParticleSize = !!i1781[9]
  i1780.multiplyDragByParticleVelocity = !!i1781[10]
  return i1780
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer"] = function (request, data, root) {
  var i1782 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer' )
  var i1783 = data
  request.r(i1783[0], i1783[1], 0, i1782, 'mesh')
  i1782.meshCount = i1783[2]
  i1782.activeVertexStreamsCount = i1783[3]
  i1782.alignment = i1783[4]
  i1782.renderMode = i1783[5]
  i1782.sortMode = i1783[6]
  i1782.lengthScale = i1783[7]
  i1782.velocityScale = i1783[8]
  i1782.cameraVelocityScale = i1783[9]
  i1782.normalDirection = i1783[10]
  i1782.sortingFudge = i1783[11]
  i1782.minParticleSize = i1783[12]
  i1782.maxParticleSize = i1783[13]
  i1782.pivot = new pc.Vec3( i1783[14], i1783[15], i1783[16] )
  request.r(i1783[17], i1783[18], 0, i1782, 'trailMaterial')
  i1782.applyActiveColorSpace = !!i1783[19]
  i1782.enabled = !!i1783[20]
  request.r(i1783[21], i1783[22], 0, i1782, 'sharedMaterial')
  var i1785 = i1783[23]
  var i1784 = []
  for(var i = 0; i < i1785.length; i += 2) {
  request.r(i1785[i + 0], i1785[i + 1], 2, i1784, '')
  }
  i1782.sharedMaterials = i1784
  i1782.receiveShadows = !!i1783[24]
  i1782.shadowCastingMode = i1783[25]
  i1782.sortingLayerID = i1783[26]
  i1782.sortingOrder = i1783[27]
  i1782.lightmapIndex = i1783[28]
  i1782.lightmapSceneIndex = i1783[29]
  i1782.lightmapScaleOffset = new pc.Vec4( i1783[30], i1783[31], i1783[32], i1783[33] )
  i1782.lightProbeUsage = i1783[34]
  i1782.reflectionProbeUsage = i1783[35]
  return i1782
}

Deserializers["UnityEngine.EventSystems.EventSystem"] = function (request, data, root) {
  var i1786 = root || request.c( 'UnityEngine.EventSystems.EventSystem' )
  var i1787 = data
  request.r(i1787[0], i1787[1], 0, i1786, 'm_FirstSelected')
  i1786.m_sendNavigationEvents = !!i1787[2]
  i1786.m_DragThreshold = i1787[3]
  return i1786
}

Deserializers["UnityEngine.InputSystem.UI.InputSystemUIInputModule"] = function (request, data, root) {
  var i1788 = root || request.c( 'UnityEngine.InputSystem.UI.InputSystemUIInputModule' )
  var i1789 = data
  i1788.m_MoveRepeatDelay = i1789[0]
  i1788.m_MoveRepeatRate = i1789[1]
  request.r(i1789[2], i1789[3], 0, i1788, 'm_XRTrackingOrigin')
  request.r(i1789[4], i1789[5], 0, i1788, 'm_ActionsAsset')
  request.r(i1789[6], i1789[7], 0, i1788, 'm_PointAction')
  request.r(i1789[8], i1789[9], 0, i1788, 'm_MoveAction')
  request.r(i1789[10], i1789[11], 0, i1788, 'm_SubmitAction')
  request.r(i1789[12], i1789[13], 0, i1788, 'm_CancelAction')
  request.r(i1789[14], i1789[15], 0, i1788, 'm_LeftClickAction')
  request.r(i1789[16], i1789[17], 0, i1788, 'm_MiddleClickAction')
  request.r(i1789[18], i1789[19], 0, i1788, 'm_RightClickAction')
  request.r(i1789[20], i1789[21], 0, i1788, 'm_ScrollWheelAction')
  request.r(i1789[22], i1789[23], 0, i1788, 'm_TrackedDevicePositionAction')
  request.r(i1789[24], i1789[25], 0, i1788, 'm_TrackedDeviceOrientationAction')
  i1788.m_DeselectOnBackgroundClick = !!i1789[26]
  i1788.m_PointerBehavior = i1789[27]
  i1788.m_CursorLockBehavior = i1789[28]
  i1788.m_ScrollDeltaPerTick = i1789[29]
  i1788.m_SendPointerHoverToParent = !!i1789[30]
  return i1788
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Canvas"] = function (request, data, root) {
  var i1790 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Canvas' )
  var i1791 = data
  i1790.planeDistance = i1791[0]
  i1790.referencePixelsPerUnit = i1791[1]
  i1790.isFallbackOverlay = !!i1791[2]
  i1790.renderMode = i1791[3]
  i1790.renderOrder = i1791[4]
  i1790.sortingLayerName = i1791[5]
  i1790.sortingOrder = i1791[6]
  i1790.scaleFactor = i1791[7]
  request.r(i1791[8], i1791[9], 0, i1790, 'worldCamera')
  i1790.overrideSorting = !!i1791[10]
  i1790.pixelPerfect = !!i1791[11]
  i1790.targetDisplay = i1791[12]
  i1790.overridePixelPerfect = !!i1791[13]
  i1790.enabled = !!i1791[14]
  return i1790
}

Deserializers["UnityEngine.UI.CanvasScaler"] = function (request, data, root) {
  var i1792 = root || request.c( 'UnityEngine.UI.CanvasScaler' )
  var i1793 = data
  i1792.m_UiScaleMode = i1793[0]
  i1792.m_ReferencePixelsPerUnit = i1793[1]
  i1792.m_ScaleFactor = i1793[2]
  i1792.m_ReferenceResolution = new pc.Vec2( i1793[3], i1793[4] )
  i1792.m_ScreenMatchMode = i1793[5]
  i1792.m_MatchWidthOrHeight = i1793[6]
  i1792.m_PhysicalUnit = i1793[7]
  i1792.m_FallbackScreenDPI = i1793[8]
  i1792.m_DefaultSpriteDPI = i1793[9]
  i1792.m_DynamicPixelsPerUnit = i1793[10]
  i1792.m_PresetInfoIsWorld = !!i1793[11]
  return i1792
}

Deserializers["UnityEngine.UI.GraphicRaycaster"] = function (request, data, root) {
  var i1794 = root || request.c( 'UnityEngine.UI.GraphicRaycaster' )
  var i1795 = data
  i1794.m_IgnoreReversedGraphics = !!i1795[0]
  i1794.m_BlockingObjects = i1795[1]
  i1794.m_BlockingMask = UnityEngine.LayerMask.FromIntegerValue( i1795[2] )
  return i1794
}

Deserializers["UIManager"] = function (request, data, root) {
  var i1796 = root || request.c( 'UIManager' )
  var i1797 = data
  request.r(i1797[0], i1797[1], 0, i1796, 'parent')
  return i1796
}

Deserializers["TabTransitionController"] = function (request, data, root) {
  var i1798 = root || request.c( 'TabTransitionController' )
  var i1799 = data
  request.r(i1799[0], i1799[1], 0, i1798, 'panelContainer')
  request.r(i1799[2], i1799[3], 0, i1798, 'lockPanelGO')
  request.r(i1799[4], i1799[5], 0, i1798, 'homePanelGO')
  request.r(i1799[6], i1799[7], 0, i1798, 'calendarPanelGO')
  request.r(i1799[8], i1799[9], 0, i1798, 'lockSlider')
  request.r(i1799[10], i1799[11], 0, i1798, 'homeSlider')
  request.r(i1799[12], i1799[13], 0, i1798, 'calendarSlider')
  i1798.startTab = i1799[14]
  return i1798
}

Deserializers["GameManagerTemp"] = function (request, data, root) {
  var i1800 = root || request.c( 'GameManagerTemp' )
  var i1801 = data
  request.r(i1801[0], i1801[1], 0, i1800, 'particle1')
  request.r(i1801[2], i1801[3], 0, i1800, 'particle2')
  request.r(i1801[4], i1801[5], 0, i1800, 'particle3')
  i1800.delayBetweenParticles = i1801[6]
  return i1800
}

Deserializers["UIBoot"] = function (request, data, root) {
  var i1802 = root || request.c( 'UIBoot' )
  var i1803 = data
  return i1802
}

Deserializers["Level_0"] = function (request, data, root) {
  var i1804 = root || request.c( 'Level_0' )
  var i1805 = data
  request.r(i1805[0], i1805[1], 0, i1804, 'targetA')
  request.r(i1805[2], i1805[3], 0, i1804, 'targetB')
  request.r(i1805[4], i1805[5], 0, i1804, 'targetC')
  i1804.lineLayer = UnityEngine.LayerMask.FromIntegerValue( i1805[6] )
  return i1804
}

Deserializers["GridManager"] = function (request, data, root) {
  var i1806 = root || request.c( 'GridManager' )
  var i1807 = data
  i1806.width = i1807[0]
  i1806.height = i1807[1]
  i1806.cellSize = i1807[2]
  i1806.origin = new pc.Vec2( i1807[3], i1807[4] )
  i1806.drawGizmos = !!i1807[5]
  i1806.drawRuntimeGrid = !!i1807[6]
  i1806.lineWidth = i1807[7]
  i1806.gridSortingOrder = i1807[8]
  request.r(i1807[9], i1807[10], 0, i1806, 'lineMaterial')
  i1806.runtimeDotsOnly = !!i1807[11]
  i1806.dotSize = i1807[12]
  request.r(i1807[13], i1807[14], 0, i1806, 'dotSprite')
  i1806.dotSortingOrder = i1807[15]
  i1806.dotColor = new pc.Color(i1807[16], i1807[17], i1807[18], i1807[19])
  i1806.drawRuntimeBackground = !!i1807[20]
  i1806.runtimeBackgroundColor = new pc.Color(i1807[21], i1807[22], i1807[23], i1807[24])
  i1806.runtimeBackgroundPaddingCells = i1807[25]
  i1806.runtimeBackgroundSortingOrder = i1807[26]
  i1806.winDotTargetCellFill = i1807[27]
  i1806.winDotScaleDuration = i1807[28]
  i1806.winDotWaveDuration = i1807[29]
  i1806.winDotScaleCurve = new pc.AnimationCurve( { keys_flow: i1807[30] } )
  return i1806
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SpriteRenderer"] = function (request, data, root) {
  var i1808 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SpriteRenderer' )
  var i1809 = data
  i1808.color = new pc.Color(i1809[0], i1809[1], i1809[2], i1809[3])
  request.r(i1809[4], i1809[5], 0, i1808, 'sprite')
  i1808.flipX = !!i1809[6]
  i1808.flipY = !!i1809[7]
  i1808.drawMode = i1809[8]
  i1808.size = new pc.Vec2( i1809[9], i1809[10] )
  i1808.tileMode = i1809[11]
  i1808.adaptiveModeThreshold = i1809[12]
  i1808.maskInteraction = i1809[13]
  i1808.spriteSortPoint = i1809[14]
  i1808.enabled = !!i1809[15]
  request.r(i1809[16], i1809[17], 0, i1808, 'sharedMaterial')
  var i1811 = i1809[18]
  var i1810 = []
  for(var i = 0; i < i1811.length; i += 2) {
  request.r(i1811[i + 0], i1811[i + 1], 2, i1810, '')
  }
  i1808.sharedMaterials = i1810
  i1808.receiveShadows = !!i1809[19]
  i1808.shadowCastingMode = i1809[20]
  i1808.sortingLayerID = i1809[21]
  i1808.sortingOrder = i1809[22]
  i1808.lightmapIndex = i1809[23]
  i1808.lightmapSceneIndex = i1809[24]
  i1808.lightmapScaleOffset = new pc.Vec4( i1809[25], i1809[26], i1809[27], i1809[28] )
  i1808.lightProbeUsage = i1809[29]
  i1808.reflectionProbeUsage = i1809[30]
  return i1808
}

Deserializers["GridWavyLineMesh"] = function (request, data, root) {
  var i1812 = root || request.c( 'GridWavyLineMesh' )
  var i1813 = data
  request.r(i1813[0], i1813[1], 0, i1812, 'grid')
  request.r(i1813[2], i1813[3], 0, i1812, 'meshFilter')
  request.r(i1813[4], i1813[5], 0, i1812, 'meshRenderer')
  request.r(i1813[6], i1813[7], 0, i1812, 'poly')
  request.r(i1813[8], i1813[9], 0, i1812, 'destroyRoot')
  request.r(i1813[10], i1813[11], 0, i1812, 'headPrefab')
  request.r(i1813[12], i1813[13], 0, i1812, 'head')
  i1812.headForwardOffsetCells = i1813[14]
  i1812.headSideOffsetCells = i1813[15]
  i1812.rotateHeadAlongDirection = !!i1813[16]
  i1812.headYOffsetWorld = i1813[17]
  i1812.headDownAlongLineCells = i1813[18]
  i1812.roundStartCap = !!i1813[19]
  i1812.startCapSegments = i1813[20]
  i1812.startCapRadiusMul = i1813[21]
  var i1815 = i1813[22]
  var i1814 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Vector2Int')))
  for(var i = 0; i < i1815.length; i += 2) {
    i1814.add(new pc.Vec2( i1815[i + 0], i1815[i + 1] ));
  }
  i1812.turnCells = i1814
  i1812.lineWidth = i1813[23]
  request.r(i1813[24], i1813[25], 0, i1812, 'material')
  i1812.showBlockedOutline = !!i1813[26]
  i1812.startFade = !!i1813[27]
  i1812.fadeStartLengthCells = i1813[28]
  i1812.fadeStartAlpha = i1813[29]
  i1812.fadeCurve = i1813[30]
  i1812.amplitudeCells = i1813[31]
  i1812.wavelengthCells = i1813[32]
  i1812.phase = i1813[33]
  i1812.uniformWave = !!i1813[34]
  i1812.uniformPhase = i1813[35]
  i1812.samplesPerCell = i1813[36]
  i1812.cornerRadiusCells = i1813[37]
  i1812.cornerSegments = i1813[38]
  i1812.cornerProtectCells = i1813[39]
  i1812.cornerProtectCurve = i1813[40]
  i1812.waveSmoothIters = i1813[41]
  i1812.cornerAmpMul = i1813[42]
  i1812.cornerSharpness = i1813[43]
  i1812.dampTailWaveWhileMoving = !!i1813[44]
  i1812.movingTailWaveAmpMul = i1813[45]
  i1812.movingTailWaveLengthCells = i1813[46]
  i1812.moveOnClick = !!i1813[47]
  i1812.moveSpeedCellsPerSec = i1813[48]
  i1812.moveSpeedMultiplier = i1813[49]
  i1812.smoothMovement = !!i1813[50]
  i1812.moveAccelerationCellsPerSec2 = i1813[51]
  i1812.moveDecelerationCellsPerSec2 = i1813[52]
  i1812.minMoveSpeedRatio = i1813[53]
  i1812.smoothMoveDistanceCells = i1813[54]
  i1812.returnAccelerationCellsPerSec2 = i1813[55]
  i1812.returnDecelerationCellsPerSec2 = i1813[56]
  i1812.moveForever = !!i1813[57]
  i1812.extraOutCells = i1813[58]
  i1812.destroyAfterMove = !!i1813[59]
  i1812.destroyDelay = i1813[60]
  i1812.blockIfAhead = !!i1813[61]
  i1812.lineLayerMask = UnityEngine.LayerMask.FromIntegerValue( i1813[62] )
  i1812.probeAheadCells = i1813[63]
  i1812.probeRadiusMul = i1813[64]
  i1812.returnToStartOnBlock = !!i1813[65]
  i1812.returnSpeedCellsPerSec = i1813[66]
  i1812.returnStopEpsCells = i1813[67]
  i1812.headAngleOffset = i1813[68]
  i1812.flipHeadWhenLeft = !!i1813[69]
  i1812.spineFacesLeftByDefault = !!i1813[70]
  i1812.maxSampleCount = i1813[71]
  i1812.colliderRebuildHzWhileMoving = i1813[72]
  i1812.blockCheckHzWhileMoving = i1813[73]
  i1812.tapMaxDuration = i1813[74]
  i1812.tapMaxMovePx = i1813[75]
  return i1812
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings"] = function (request, data, root) {
  var i1818 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings' )
  var i1819 = data
  i1818.ambientIntensity = i1819[0]
  i1818.reflectionIntensity = i1819[1]
  i1818.ambientMode = i1819[2]
  i1818.ambientLight = new pc.Color(i1819[3], i1819[4], i1819[5], i1819[6])
  i1818.ambientSkyColor = new pc.Color(i1819[7], i1819[8], i1819[9], i1819[10])
  i1818.ambientGroundColor = new pc.Color(i1819[11], i1819[12], i1819[13], i1819[14])
  i1818.ambientEquatorColor = new pc.Color(i1819[15], i1819[16], i1819[17], i1819[18])
  i1818.fogColor = new pc.Color(i1819[19], i1819[20], i1819[21], i1819[22])
  i1818.fogEndDistance = i1819[23]
  i1818.fogStartDistance = i1819[24]
  i1818.fogDensity = i1819[25]
  i1818.fog = !!i1819[26]
  request.r(i1819[27], i1819[28], 0, i1818, 'skybox')
  i1818.fogMode = i1819[29]
  var i1821 = i1819[30]
  var i1820 = []
  for(var i = 0; i < i1821.length; i += 1) {
    i1820.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap', i1821[i + 0]) );
  }
  i1818.lightmaps = i1820
  i1818.lightProbes = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes', i1819[31], i1818.lightProbes)
  i1818.lightmapsMode = i1819[32]
  i1818.mixedBakeMode = i1819[33]
  i1818.environmentLightingMode = i1819[34]
  i1818.ambientProbe = new pc.SphericalHarmonicsL2(i1819[35])
  request.r(i1819[36], i1819[37], 0, i1818, 'customReflection')
  request.r(i1819[38], i1819[39], 0, i1818, 'defaultReflection')
  i1818.defaultReflectionMode = i1819[40]
  i1818.defaultReflectionResolution = i1819[41]
  i1818.sunLightObjectId = i1819[42]
  i1818.pixelLightCount = i1819[43]
  i1818.defaultReflectionHDR = !!i1819[44]
  i1818.hasLightDataAsset = !!i1819[45]
  i1818.hasManualGenerate = !!i1819[46]
  return i1818
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap"] = function (request, data, root) {
  var i1824 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap' )
  var i1825 = data
  request.r(i1825[0], i1825[1], 0, i1824, 'lightmapColor')
  request.r(i1825[2], i1825[3], 0, i1824, 'lightmapDirection')
  request.r(i1825[4], i1825[5], 0, i1824, 'shadowMask')
  return i1824
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes"] = function (request, data, root) {
  var i1826 = root || new UnityEngine.LightProbes()
  var i1827 = data
  return i1826
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader"] = function (request, data, root) {
  var i1834 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader' )
  var i1835 = data
  var i1837 = i1835[0]
  var i1836 = new (System.Collections.Generic.List$1(Bridge.ns('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError')))
  for(var i = 0; i < i1837.length; i += 1) {
    i1836.add(request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError', i1837[i + 0]));
  }
  i1834.ShaderCompilationErrors = i1836
  i1834.name = i1835[1]
  i1834.guid = i1835[2]
  var i1839 = i1835[3]
  var i1838 = []
  for(var i = 0; i < i1839.length; i += 1) {
    i1838.push( i1839[i + 0] );
  }
  i1834.shaderDefinedKeywords = i1838
  var i1841 = i1835[4]
  var i1840 = []
  for(var i = 0; i < i1841.length; i += 1) {
    i1840.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass', i1841[i + 0]) );
  }
  i1834.passes = i1840
  var i1843 = i1835[5]
  var i1842 = []
  for(var i = 0; i < i1843.length; i += 1) {
    i1842.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass', i1843[i + 0]) );
  }
  i1834.usePasses = i1842
  var i1845 = i1835[6]
  var i1844 = []
  for(var i = 0; i < i1845.length; i += 1) {
    i1844.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue', i1845[i + 0]) );
  }
  i1834.defaultParameterValues = i1844
  request.r(i1835[7], i1835[8], 0, i1834, 'unityFallbackShader')
  i1834.readDepth = !!i1835[9]
  i1834.hasDepthOnlyPass = !!i1835[10]
  i1834.isCreatedByShaderGraph = !!i1835[11]
  i1834.disableBatching = !!i1835[12]
  i1834.compiled = !!i1835[13]
  return i1834
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError"] = function (request, data, root) {
  var i1848 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError' )
  var i1849 = data
  i1848.shaderName = i1849[0]
  i1848.errorMessage = i1849[1]
  return i1848
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass"] = function (request, data, root) {
  var i1852 = root || new pc.UnityShaderPass()
  var i1853 = data
  i1852.id = i1853[0]
  i1852.subShaderIndex = i1853[1]
  i1852.name = i1853[2]
  i1852.passType = i1853[3]
  i1852.grabPassTextureName = i1853[4]
  i1852.usePass = !!i1853[5]
  i1852.zTest = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1853[6], i1852.zTest)
  i1852.zWrite = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1853[7], i1852.zWrite)
  i1852.culling = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1853[8], i1852.culling)
  i1852.blending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i1853[9], i1852.blending)
  i1852.alphaBlending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i1853[10], i1852.alphaBlending)
  i1852.colorWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1853[11], i1852.colorWriteMask)
  i1852.offsetUnits = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1853[12], i1852.offsetUnits)
  i1852.offsetFactor = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1853[13], i1852.offsetFactor)
  i1852.stencilRef = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1853[14], i1852.stencilRef)
  i1852.stencilReadMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1853[15], i1852.stencilReadMask)
  i1852.stencilWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1853[16], i1852.stencilWriteMask)
  i1852.stencilOp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i1853[17], i1852.stencilOp)
  i1852.stencilOpFront = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i1853[18], i1852.stencilOpFront)
  i1852.stencilOpBack = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i1853[19], i1852.stencilOpBack)
  var i1855 = i1853[20]
  var i1854 = []
  for(var i = 0; i < i1855.length; i += 1) {
    i1854.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag', i1855[i + 0]) );
  }
  i1852.tags = i1854
  var i1857 = i1853[21]
  var i1856 = []
  for(var i = 0; i < i1857.length; i += 1) {
    i1856.push( i1857[i + 0] );
  }
  i1852.passDefinedKeywords = i1856
  var i1859 = i1853[22]
  var i1858 = []
  for(var i = 0; i < i1859.length; i += 1) {
    i1858.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup', i1859[i + 0]) );
  }
  i1852.passDefinedKeywordGroups = i1858
  var i1861 = i1853[23]
  var i1860 = []
  for(var i = 0; i < i1861.length; i += 1) {
    i1860.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i1861[i + 0]) );
  }
  i1852.variants = i1860
  var i1863 = i1853[24]
  var i1862 = []
  for(var i = 0; i < i1863.length; i += 1) {
    i1862.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i1863[i + 0]) );
  }
  i1852.excludedVariants = i1862
  i1852.hasDepthReader = !!i1853[25]
  return i1852
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value"] = function (request, data, root) {
  var i1864 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value' )
  var i1865 = data
  i1864.val = i1865[0]
  i1864.name = i1865[1]
  return i1864
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending"] = function (request, data, root) {
  var i1866 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending' )
  var i1867 = data
  i1866.src = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1867[0], i1866.src)
  i1866.dst = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1867[1], i1866.dst)
  i1866.op = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1867[2], i1866.op)
  return i1866
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp"] = function (request, data, root) {
  var i1868 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp' )
  var i1869 = data
  i1868.pass = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1869[0], i1868.pass)
  i1868.fail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1869[1], i1868.fail)
  i1868.zFail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1869[2], i1868.zFail)
  i1868.comp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1869[3], i1868.comp)
  return i1868
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag"] = function (request, data, root) {
  var i1872 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag' )
  var i1873 = data
  i1872.name = i1873[0]
  i1872.value = i1873[1]
  return i1872
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup"] = function (request, data, root) {
  var i1876 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup' )
  var i1877 = data
  var i1879 = i1877[0]
  var i1878 = []
  for(var i = 0; i < i1879.length; i += 1) {
    i1878.push( i1879[i + 0] );
  }
  i1876.keywords = i1878
  i1876.hasDiscard = !!i1877[1]
  return i1876
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant"] = function (request, data, root) {
  var i1882 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant' )
  var i1883 = data
  i1882.passId = i1883[0]
  i1882.subShaderIndex = i1883[1]
  var i1885 = i1883[2]
  var i1884 = []
  for(var i = 0; i < i1885.length; i += 1) {
    i1884.push( i1885[i + 0] );
  }
  i1882.keywords = i1884
  i1882.vertexProgram = i1883[3]
  i1882.fragmentProgram = i1883[4]
  i1882.exportedForWebGl2 = !!i1883[5]
  i1882.readDepth = !!i1883[6]
  return i1882
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass"] = function (request, data, root) {
  var i1888 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass' )
  var i1889 = data
  request.r(i1889[0], i1889[1], 0, i1888, 'shader')
  i1888.pass = i1889[2]
  return i1888
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue"] = function (request, data, root) {
  var i1892 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue' )
  var i1893 = data
  i1892.name = i1893[0]
  i1892.type = i1893[1]
  i1892.value = new pc.Vec4( i1893[2], i1893[3], i1893[4], i1893[5] )
  i1892.textureValue = i1893[6]
  i1892.shaderPropertyFlag = i1893[7]
  return i1892
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Sprite"] = function (request, data, root) {
  var i1894 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Sprite' )
  var i1895 = data
  i1894.name = i1895[0]
  request.r(i1895[1], i1895[2], 0, i1894, 'texture')
  i1894.aabb = i1895[3]
  i1894.vertices = i1895[4]
  i1894.triangles = i1895[5]
  i1894.textureRect = UnityEngine.Rect.MinMaxRect(i1895[6], i1895[7], i1895[8], i1895[9])
  i1894.packedRect = UnityEngine.Rect.MinMaxRect(i1895[10], i1895[11], i1895[12], i1895[13])
  i1894.border = new pc.Vec4( i1895[14], i1895[15], i1895[16], i1895[17] )
  i1894.transparency = i1895[18]
  i1894.bounds = i1895[19]
  i1894.pixelsPerUnit = i1895[20]
  i1894.textureWidth = i1895[21]
  i1894.textureHeight = i1895[22]
  i1894.nativeSize = new pc.Vec2( i1895[23], i1895[24] )
  i1894.pivot = new pc.Vec2( i1895[25], i1895[26] )
  i1894.textureRectOffset = new pc.Vec2( i1895[27], i1895[28] )
  return i1894
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font"] = function (request, data, root) {
  var i1896 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font' )
  var i1897 = data
  i1896.name = i1897[0]
  i1896.ascent = i1897[1]
  i1896.originalLineHeight = i1897[2]
  i1896.fontSize = i1897[3]
  var i1899 = i1897[4]
  var i1898 = []
  for(var i = 0; i < i1899.length; i += 1) {
    i1898.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo', i1899[i + 0]) );
  }
  i1896.characterInfo = i1898
  request.r(i1897[5], i1897[6], 0, i1896, 'texture')
  i1896.originalFontSize = i1897[7]
  return i1896
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo"] = function (request, data, root) {
  var i1902 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo' )
  var i1903 = data
  i1902.index = i1903[0]
  i1902.advance = i1903[1]
  i1902.bearing = i1903[2]
  i1902.glyphWidth = i1903[3]
  i1902.glyphHeight = i1903[4]
  i1902.minX = i1903[5]
  i1902.maxX = i1903[6]
  i1902.minY = i1903[7]
  i1902.maxY = i1903[8]
  i1902.uvBottomLeftX = i1903[9]
  i1902.uvBottomLeftY = i1903[10]
  i1902.uvBottomRightX = i1903[11]
  i1902.uvBottomRightY = i1903[12]
  i1902.uvTopLeftX = i1903[13]
  i1902.uvTopLeftY = i1903[14]
  i1902.uvTopRightX = i1903[15]
  i1902.uvTopRightY = i1903[16]
  return i1902
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.TextAsset"] = function (request, data, root) {
  var i1904 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.TextAsset' )
  var i1905 = data
  i1904.name = i1905[0]
  i1904.bytes64 = i1905[1]
  i1904.data = i1905[2]
  return i1904
}

Deserializers["UnityEngine.InputSystem.InputActionAsset"] = function (request, data, root) {
  var i1906 = root || request.c( 'UnityEngine.InputSystem.InputActionAsset' )
  var i1907 = data
  var i1909 = i1907[0]
  var i1908 = []
  for(var i = 0; i < i1909.length; i += 1) {
    i1908.push( request.d('UnityEngine.InputSystem.InputActionMap', i1909[i + 0]) );
  }
  i1906.m_ActionMaps = i1908
  var i1911 = i1907[1]
  var i1910 = []
  for(var i = 0; i < i1911.length; i += 1) {
    i1910.push( request.d('UnityEngine.InputSystem.InputControlScheme', i1911[i + 0]) );
  }
  i1906.m_ControlSchemes = i1910
  i1906.m_IsProjectWide = !!i1907[2]
  return i1906
}

Deserializers["UnityEngine.InputSystem.InputActionMap"] = function (request, data, root) {
  var i1914 = root || request.c( 'UnityEngine.InputSystem.InputActionMap' )
  var i1915 = data
  i1914.m_Name = i1915[0]
  i1914.m_Id = i1915[1]
  request.r(i1915[2], i1915[3], 0, i1914, 'm_Asset')
  var i1917 = i1915[4]
  var i1916 = []
  for(var i = 0; i < i1917.length; i += 1) {
    i1916.push( request.d('UnityEngine.InputSystem.InputAction', i1917[i + 0]) );
  }
  i1914.m_Actions = i1916
  var i1919 = i1915[5]
  var i1918 = []
  for(var i = 0; i < i1919.length; i += 1) {
    i1918.push( request.d('UnityEngine.InputSystem.InputBinding', i1919[i + 0]) );
  }
  i1914.m_Bindings = i1918
  return i1914
}

Deserializers["UnityEngine.InputSystem.InputAction"] = function (request, data, root) {
  var i1922 = root || request.c( 'UnityEngine.InputSystem.InputAction' )
  var i1923 = data
  i1922.m_Name = i1923[0]
  i1922.m_Type = i1923[1]
  i1922.m_ExpectedControlType = i1923[2]
  i1922.m_Id = i1923[3]
  i1922.m_Processors = i1923[4]
  i1922.m_Interactions = i1923[5]
  var i1925 = i1923[6]
  var i1924 = []
  for(var i = 0; i < i1925.length; i += 1) {
    i1924.push( request.d('UnityEngine.InputSystem.InputBinding', i1925[i + 0]) );
  }
  i1922.m_SingletonActionBindings = i1924
  i1922.m_Flags = i1923[7]
  return i1922
}

Deserializers["UnityEngine.InputSystem.InputBinding"] = function (request, data, root) {
  var i1928 = root || request.c( 'UnityEngine.InputSystem.InputBinding' )
  var i1929 = data
  i1928.m_Name = i1929[0]
  i1928.m_Id = i1929[1]
  i1928.m_Path = i1929[2]
  i1928.m_Interactions = i1929[3]
  i1928.m_Processors = i1929[4]
  i1928.m_Groups = i1929[5]
  i1928.m_Action = i1929[6]
  i1928.m_Flags = i1929[7]
  return i1928
}

Deserializers["UnityEngine.InputSystem.InputControlScheme"] = function (request, data, root) {
  var i1932 = root || request.c( 'UnityEngine.InputSystem.InputControlScheme' )
  var i1933 = data
  i1932.m_Name = i1933[0]
  i1932.m_BindingGroup = i1933[1]
  var i1935 = i1933[2]
  var i1934 = []
  for(var i = 0; i < i1935.length; i += 1) {
    i1934.push( request.d('UnityEngine.InputSystem.InputControlScheme+DeviceRequirement', i1935[i + 0]) );
  }
  i1932.m_DeviceRequirements = i1934
  return i1932
}

Deserializers["UnityEngine.InputSystem.InputControlScheme+DeviceRequirement"] = function (request, data, root) {
  var i1938 = root || request.c( 'UnityEngine.InputSystem.InputControlScheme+DeviceRequirement' )
  var i1939 = data
  i1938.m_ControlPath = i1939[0]
  i1938.m_Flags = i1939[1]
  return i1938
}

Deserializers["UnityEngine.InputSystem.InputActionReference"] = function (request, data, root) {
  var i1940 = root || request.c( 'UnityEngine.InputSystem.InputActionReference' )
  var i1941 = data
  request.r(i1941[0], i1941[1], 0, i1940, 'm_Asset')
  i1940.m_ActionId = i1941[2]
  return i1940
}

Deserializers["Spine.Unity.SkeletonDataAsset"] = function (request, data, root) {
  var i1942 = root || request.c( 'Spine.Unity.SkeletonDataAsset' )
  var i1943 = data
  var i1945 = i1943[0]
  var i1944 = []
  for(var i = 0; i < i1945.length; i += 2) {
  request.r(i1945[i + 0], i1945[i + 1], 2, i1944, '')
  }
  i1942.atlasAssets = i1944
  i1942.scale = i1943[1]
  request.r(i1943[2], i1943[3], 0, i1942, 'skeletonJSON')
  i1942.isUpgradingBlendModeMaterials = !!i1943[4]
  i1942.blendModeMaterials = request.d('Spine.Unity.BlendModeMaterials', i1943[5], i1942.blendModeMaterials)
  var i1947 = i1943[6]
  var i1946 = new (System.Collections.Generic.List$1(Bridge.ns('Spine.Unity.SkeletonDataModifierAsset')))
  for(var i = 0; i < i1947.length; i += 2) {
  request.r(i1947[i + 0], i1947[i + 1], 1, i1946, '')
  }
  i1942.skeletonDataModifiers = i1946
  var i1949 = i1943[7]
  var i1948 = []
  for(var i = 0; i < i1949.length; i += 1) {
    i1948.push( i1949[i + 0] );
  }
  i1942.fromAnimation = i1948
  var i1951 = i1943[8]
  var i1950 = []
  for(var i = 0; i < i1951.length; i += 1) {
    i1950.push( i1951[i + 0] );
  }
  i1942.toAnimation = i1950
  i1942.duration = i1943[9]
  i1942.defaultMix = i1943[10]
  request.r(i1943[11], i1943[12], 0, i1942, 'controller')
  return i1942
}

Deserializers["Spine.Unity.BlendModeMaterials"] = function (request, data, root) {
  var i1954 = root || request.c( 'Spine.Unity.BlendModeMaterials' )
  var i1955 = data
  i1954.applyAdditiveMaterial = !!i1955[0]
  var i1957 = i1955[1]
  var i1956 = new (System.Collections.Generic.List$1(Bridge.ns('Spine.Unity.BlendModeMaterials+ReplacementMaterial')))
  for(var i = 0; i < i1957.length; i += 1) {
    i1956.add(request.d('Spine.Unity.BlendModeMaterials+ReplacementMaterial', i1957[i + 0]));
  }
  i1954.additiveMaterials = i1956
  var i1959 = i1955[2]
  var i1958 = new (System.Collections.Generic.List$1(Bridge.ns('Spine.Unity.BlendModeMaterials+ReplacementMaterial')))
  for(var i = 0; i < i1959.length; i += 1) {
    i1958.add(request.d('Spine.Unity.BlendModeMaterials+ReplacementMaterial', i1959[i + 0]));
  }
  i1954.multiplyMaterials = i1958
  var i1961 = i1955[3]
  var i1960 = new (System.Collections.Generic.List$1(Bridge.ns('Spine.Unity.BlendModeMaterials+ReplacementMaterial')))
  for(var i = 0; i < i1961.length; i += 1) {
    i1960.add(request.d('Spine.Unity.BlendModeMaterials+ReplacementMaterial', i1961[i + 0]));
  }
  i1954.screenMaterials = i1960
  i1954.requiresBlendModeMaterials = !!i1955[4]
  return i1954
}

Deserializers["Spine.Unity.BlendModeMaterials+ReplacementMaterial"] = function (request, data, root) {
  var i1964 = root || request.c( 'Spine.Unity.BlendModeMaterials+ReplacementMaterial' )
  var i1965 = data
  i1964.pageName = i1965[0]
  request.r(i1965[1], i1965[2], 0, i1964, 'material')
  return i1964
}

Deserializers["Spine.Unity.SpineAtlasAsset"] = function (request, data, root) {
  var i1968 = root || request.c( 'Spine.Unity.SpineAtlasAsset' )
  var i1969 = data
  request.r(i1969[0], i1969[1], 0, i1968, 'atlasFile')
  var i1971 = i1969[2]
  var i1970 = []
  for(var i = 0; i < i1971.length; i += 2) {
  request.r(i1971[i + 0], i1971[i + 1], 2, i1970, '')
  }
  i1968.materials = i1970
  return i1968
}

Deserializers["MonthlyArtConfig"] = function (request, data, root) {
  var i1972 = root || request.c( 'MonthlyArtConfig' )
  var i1973 = data
  var i1975 = i1973[0]
  var i1974 = []
  for(var i = 0; i < i1975.length; i += 1) {
    i1974.push( request.d('MonthlyArtConfig+MonthArt', i1975[i + 0]) );
  }
  i1972.months = i1974
  return i1972
}

Deserializers["MonthlyArtConfig+MonthArt"] = function (request, data, root) {
  var i1978 = root || request.c( 'MonthlyArtConfig+MonthArt' )
  var i1979 = data
  request.r(i1979[0], i1979[1], 0, i1978, 'baseSprite')
  request.r(i1979[2], i1979[3], 0, i1978, 'fillSprite')
  return i1978
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources"] = function (request, data, root) {
  var i1980 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources' )
  var i1981 = data
  var i1983 = i1981[0]
  var i1982 = []
  for(var i = 0; i < i1983.length; i += 1) {
    i1982.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Resources+File', i1983[i + 0]) );
  }
  i1980.files = i1982
  i1980.componentToPrefabIds = i1981[1]
  return i1980
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources+File"] = function (request, data, root) {
  var i1986 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources+File' )
  var i1987 = data
  i1986.path = i1987[0]
  request.r(i1987[1], i1987[2], 0, i1986, 'unityObject')
  return i1986
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings"] = function (request, data, root) {
  var i1988 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings' )
  var i1989 = data
  var i1991 = i1989[0]
  var i1990 = []
  for(var i = 0; i < i1991.length; i += 1) {
    i1990.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder', i1991[i + 0]) );
  }
  i1988.scriptsExecutionOrder = i1990
  var i1993 = i1989[1]
  var i1992 = []
  for(var i = 0; i < i1993.length; i += 1) {
    i1992.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer', i1993[i + 0]) );
  }
  i1988.sortingLayers = i1992
  var i1995 = i1989[2]
  var i1994 = []
  for(var i = 0; i < i1995.length; i += 1) {
    i1994.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer', i1995[i + 0]) );
  }
  i1988.cullingLayers = i1994
  i1988.timeSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings', i1989[3], i1988.timeSettings)
  i1988.physicsSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings', i1989[4], i1988.physicsSettings)
  i1988.physics2DSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings', i1989[5], i1988.physics2DSettings)
  i1988.qualitySettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i1989[6], i1988.qualitySettings)
  i1988.enableRealtimeShadows = !!i1989[7]
  i1988.enableAutoInstancing = !!i1989[8]
  i1988.enableStaticBatching = !!i1989[9]
  i1988.enableDynamicBatching = !!i1989[10]
  i1988.usePreservativeDynamicBatching = !!i1989[11]
  i1988.lightmapEncodingQuality = i1989[12]
  i1988.desiredColorSpace = i1989[13]
  var i1997 = i1989[14]
  var i1996 = []
  for(var i = 0; i < i1997.length; i += 1) {
    i1996.push( i1997[i + 0] );
  }
  i1988.allTags = i1996
  return i1988
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder"] = function (request, data, root) {
  var i2000 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder' )
  var i2001 = data
  i2000.name = i2001[0]
  i2000.value = i2001[1]
  return i2000
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer"] = function (request, data, root) {
  var i2004 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer' )
  var i2005 = data
  i2004.id = i2005[0]
  i2004.name = i2005[1]
  i2004.value = i2005[2]
  return i2004
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer"] = function (request, data, root) {
  var i2008 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer' )
  var i2009 = data
  i2008.id = i2009[0]
  i2008.name = i2009[1]
  return i2008
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings"] = function (request, data, root) {
  var i2010 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings' )
  var i2011 = data
  i2010.fixedDeltaTime = i2011[0]
  i2010.maximumDeltaTime = i2011[1]
  i2010.timeScale = i2011[2]
  i2010.maximumParticleTimestep = i2011[3]
  return i2010
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings"] = function (request, data, root) {
  var i2012 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings' )
  var i2013 = data
  i2012.gravity = new pc.Vec3( i2013[0], i2013[1], i2013[2] )
  i2012.defaultSolverIterations = i2013[3]
  i2012.bounceThreshold = i2013[4]
  i2012.autoSyncTransforms = !!i2013[5]
  i2012.autoSimulation = !!i2013[6]
  var i2015 = i2013[7]
  var i2014 = []
  for(var i = 0; i < i2015.length; i += 1) {
    i2014.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask', i2015[i + 0]) );
  }
  i2012.collisionMatrix = i2014
  return i2012
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask"] = function (request, data, root) {
  var i2018 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask' )
  var i2019 = data
  i2018.enabled = !!i2019[0]
  i2018.layerId = i2019[1]
  i2018.otherLayerId = i2019[2]
  return i2018
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings"] = function (request, data, root) {
  var i2020 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings' )
  var i2021 = data
  request.r(i2021[0], i2021[1], 0, i2020, 'material')
  i2020.gravity = new pc.Vec2( i2021[2], i2021[3] )
  i2020.positionIterations = i2021[4]
  i2020.velocityIterations = i2021[5]
  i2020.velocityThreshold = i2021[6]
  i2020.maxLinearCorrection = i2021[7]
  i2020.maxAngularCorrection = i2021[8]
  i2020.maxTranslationSpeed = i2021[9]
  i2020.maxRotationSpeed = i2021[10]
  i2020.baumgarteScale = i2021[11]
  i2020.baumgarteTOIScale = i2021[12]
  i2020.timeToSleep = i2021[13]
  i2020.linearSleepTolerance = i2021[14]
  i2020.angularSleepTolerance = i2021[15]
  i2020.defaultContactOffset = i2021[16]
  i2020.autoSimulation = !!i2021[17]
  i2020.queriesHitTriggers = !!i2021[18]
  i2020.queriesStartInColliders = !!i2021[19]
  i2020.callbacksOnDisable = !!i2021[20]
  i2020.reuseCollisionCallbacks = !!i2021[21]
  i2020.autoSyncTransforms = !!i2021[22]
  var i2023 = i2021[23]
  var i2022 = []
  for(var i = 0; i < i2023.length; i += 1) {
    i2022.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask', i2023[i + 0]) );
  }
  i2020.collisionMatrix = i2022
  return i2020
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask"] = function (request, data, root) {
  var i2026 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask' )
  var i2027 = data
  i2026.enabled = !!i2027[0]
  i2026.layerId = i2027[1]
  i2026.otherLayerId = i2027[2]
  return i2026
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.QualitySettings"] = function (request, data, root) {
  var i2028 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.QualitySettings' )
  var i2029 = data
  var i2031 = i2029[0]
  var i2030 = []
  for(var i = 0; i < i2031.length; i += 1) {
    i2030.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i2031[i + 0]) );
  }
  i2028.qualityLevels = i2030
  var i2033 = i2029[1]
  var i2032 = []
  for(var i = 0; i < i2033.length; i += 1) {
    i2032.push( i2033[i + 0] );
  }
  i2028.names = i2032
  i2028.shadows = i2029[2]
  i2028.anisotropicFiltering = i2029[3]
  i2028.antiAliasing = i2029[4]
  i2028.lodBias = i2029[5]
  i2028.shadowCascades = i2029[6]
  i2028.shadowDistance = i2029[7]
  i2028.shadowmaskMode = i2029[8]
  i2028.shadowProjection = i2029[9]
  i2028.shadowResolution = i2029[10]
  i2028.softParticles = !!i2029[11]
  i2028.softVegetation = !!i2029[12]
  i2028.activeColorSpace = i2029[13]
  i2028.desiredColorSpace = i2029[14]
  i2028.masterTextureLimit = i2029[15]
  i2028.maxQueuedFrames = i2029[16]
  i2028.particleRaycastBudget = i2029[17]
  i2028.pixelLightCount = i2029[18]
  i2028.realtimeReflectionProbes = !!i2029[19]
  i2028.shadowCascade2Split = i2029[20]
  i2028.shadowCascade4Split = new pc.Vec3( i2029[21], i2029[22], i2029[23] )
  i2028.streamingMipmapsActive = !!i2029[24]
  i2028.vSyncCount = i2029[25]
  i2028.asyncUploadBufferSize = i2029[26]
  i2028.asyncUploadTimeSlice = i2029[27]
  i2028.billboardsFaceCameraPosition = !!i2029[28]
  i2028.shadowNearPlaneOffset = i2029[29]
  i2028.streamingMipmapsMemoryBudget = i2029[30]
  i2028.maximumLODLevel = i2029[31]
  i2028.streamingMipmapsAddAllCameras = !!i2029[32]
  i2028.streamingMipmapsMaxLevelReduction = i2029[33]
  i2028.streamingMipmapsRenderersPerFrame = i2029[34]
  i2028.resolutionScalingFixedDPIFactor = i2029[35]
  i2028.streamingMipmapsMaxFileIORequests = i2029[36]
  i2028.currentQualityLevel = i2029[37]
  return i2028
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame"] = function (request, data, root) {
  var i2038 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame' )
  var i2039 = data
  i2038.weight = i2039[0]
  i2038.vertices = i2039[1]
  i2038.normals = i2039[2]
  i2038.tangents = i2039[3]
  return i2038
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

Deserializers.buildID = "f758bea3-3fc8-4abd-a508-4478495725f0";

Deserializers.runtimeInitializeOnLoadInfos = [[["UnityEngine","Experimental","Rendering","ScriptableRuntimeReflectionSystemSettings","ScriptingDirtyReflectionSystemInstance"]],[["DG","Tweening","DOTween","RuntimeOnLoad"],["UnityEngine","InputSystem","InputSystem","RunInitialUpdate"],["Unity","VisualScripting","RuntimeVSUsageUtility","RuntimeInitializeOnLoadBeforeSceneLoad"]],[["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"],["$BurstDirectCallInitializer","Initialize"]],[],[["Spine","Unity","AttachmentTools","AtlasUtilities","Init"],["UnityEngine","InputSystem","UI","InputSystemUIInputModule","ResetDefaultActions"],["UnityEngine","InputSystem","InputSystem","RunInitializeInPlayer"]]];

Deserializers.typeNameToIdMap = function(){ var i = 0; return Deserializers.types.reduce( function( res, item ) { res[ item ] = i++; return res; }, {} ) }()

