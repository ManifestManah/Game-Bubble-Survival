using System;

namespace RetakesWeaponRounds.Models;


/// <summary>
/// Represents damage and round based statistics for a single player.
/// </summary>
internal class PlayerStatistics
{
    /// <summary>
    /// The unique Steam ID of the player this statistics object belongs to
    /// </summary>
    public ulong SteamId { get; private set; }

    /// <summary>
    /// The total amount of damage dealt by this player since tracking started
    /// </summary>
    public int TotalDamageDealt { get; private set; }

    /// <summary>
    /// The total number of rounds this player has participated in since tracking started
    /// </summary>
    public int RoundsPlayed { get; private set; }

    /// <summary>
    /// The average damage dealt per round by the player
    /// Returns 0 if no rounds have been recorded
    /// </summary>
    public float AverageDamagePerRound
    {
        get
        {
            if (RoundsPlayed == 0)
            {
                return 0.0f;
            }

            return (float)TotalDamageDealt / (float)RoundsPlayed;
        }
    }

    public PlayerStatistics(ulong steamId)
    {
        SteamId = steamId;
        TotalDamageDealt = 0;
        RoundsPlayed = 0;
    }


    /// <summary>
    /// Adds damage to the total damage dealt by the player and ignores potential negative damage values
    /// </summary>
    public void AddDamage(int damageAmount)
    {
        if (damageAmount < 0)
        {
            return;
        }

        TotalDamageDealt += damageAmount;
    }


    /// <summary>
    /// Increments the number of rounds played by the player by 1
    /// </summary>
    public void IncrementRoundsPlayed()
    {
        RoundsPlayed++;
    }


    /// <summary>
    /// Resets all statistics for the player.
    /// </summary>
    public void Reset()
    {
        TotalDamageDealt = 0;
        RoundsPlayed = 0;
    }
}

