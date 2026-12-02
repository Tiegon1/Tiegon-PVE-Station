// SPDX-FileCopyrightText: 2024 Aiden <aiden@djkraz.com>
// SPDX-FileCopyrightText: 2024 Aidenkrz <aiden@djkraz.com>
// SPDX-FileCopyrightText: 2024 Piras314 <p1r4s@proton.me>
// SPDX-FileCopyrightText: 2024 Tadeo <td12233a@gmail.com>
// SPDX-FileCopyrightText: 2024 fishbait <gnesse@gmail.com>
// SPDX-FileCopyrightText: 2025 taydeo <td12233a@gmail.com>
//
// SPDX-License-Identifier: AGPL-3.0-or-later AND MIT

using Content.Shared.FixedPoint;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;

namespace Content.Server.Medical.Components;

[RegisterComponent, AutoGenerateComponentPause]
public sealed partial class MedicalPatchComponent : Component
{
    [DataField]
    public string SolutionName = "patch"; //now named patch
    [DataField]
    public FixedPoint2 TransferAmount = FixedPoint2.New(1);
    /// <summary>
    ///  if this is a single use patch, gets destroyed or replaced when empty or removed.
    /// </summary>
    [DataField]
    public bool SingleUse = false;
    /// <summary>
    ///  if single use what the Entity shud be replaced whit
    /// </summary>
    [DataField]
    public string? TrashObject = "UsedMedicalPatch";
    /// <summary>
    /// if any set ammount shud be transfered when the patch is attatched,
    /// </summary>
    [DataField]
    public FixedPoint2 InjectAmmountOnAttatch = FixedPoint2.New(0);
    /// <summary>
    /// if a Percentage of the remaining soulution shud be transfered when attatched, use 0 - 100
    /// </summary>
    [DataField]
    public FixedPoint2 InjectPercentageOnAttatch = FixedPoint2.New(0);
    ///<summary>
    ///The time at which the injection will happen.
    ///</summary>
    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer)), AutoPausedField]
    public TimeSpan NextUpdate;
    ///<summary>
    ///The delay between each injection in seconds.
    ///</summary>
   [DataField]
    public TimeSpan UpdateInterval = TimeSpan.FromSeconds(0);
}


