using System.Collections.Generic;

/// <summary>
/// Return vote after a cleared sector run (sloplike-run-review-polish K4): nobody is
/// sent home while the loot is being sorted. Every member in the arena confirms
/// "Back to Lantern Hold"; the trip starts once all of them are ready. Pure, so
/// solo and group cases are pinned without netcode.
/// </summary>
public sealed class SectorReturnVote
{
    readonly HashSet<ulong> members;
    readonly HashSet<ulong> ready = new HashSet<ulong>();

    public SectorReturnVote(IEnumerable<ulong> memberIds) => members = new HashSet<ulong>(memberIds);

    public int Members => members.Count;
    public int Ready => ready.Count;
    public bool AllReady => members.Count > 0 && ready.Count == members.Count;
    public IEnumerable<ulong> MemberIds => members;

    public bool IsMember(ulong id) => members.Contains(id);
    public bool IsReady(ulong id) => ready.Contains(id);

    /// <summary>Mark a member ready; false for strangers and repeats.</summary>
    public bool MarkReady(ulong id) => members.Contains(id) && ready.Add(id);

    /// <summary>A member left the session: the rest no longer waits for them.</summary>
    public void Drop(ulong id)
    {
        members.Remove(id);
        ready.Remove(id);
    }
}
