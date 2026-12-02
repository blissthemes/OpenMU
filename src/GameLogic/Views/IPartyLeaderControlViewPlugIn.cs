// <copyright file="IPartyLeaderControlViewPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Views;

/// <summary>
/// Notifies a party member that the party leader toggled Follow or MUHelper control.
/// </summary>
public interface IPartyLeaderControlViewPlugIn : IViewPlugIn
{
    /// <summary>
    /// Sends the control action to the client.
    /// </summary>
    /// <param name="action">1 = Follow toggle, 2 = Helper toggle.</param>
    ValueTask NotifyPartyLeaderControlAsync(byte action);
}
