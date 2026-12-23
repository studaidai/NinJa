using UnityEngine;

/// <summary>
/// 弹夹 UI：按子弹对象池里"还能用几发"来显示图标数量。
/// 把子弹图标从左到右拖进 icons 数组，池子里少一发就从右边隐藏一个图标，多一发就重新显示。
/// </summary>
public class BulletAmmoUI : MonoBehaviour
{
    [Header("引用")]
    public PlayerControl player;   // 玩家（读子弹池余量），留空会自动在场景里找
    public GameObject[] icons;     // 子弹图标，按从左到右的顺序拖进来

    private int lastCount = -1;    // 上一次显示的数量，数量没变就不用改 UI

    private void Start()
    {
        if (player == null) player = FindObjectOfType<PlayerControl>();

        if (icons == null || icons.Length == 0)
        {
            Debug.LogWarning("BulletAmmoUI：还没有把子弹图标拖进 Icons 数组", this);
            enabled = false;
            return;
        }

        // 按屏幕横坐标从左到右重新排一遍，拖进数组时顺序反了也能自动纠正
        System.Array.Sort(icons, (a, b) =>
        {
            if (a == null || b == null) return 0; // 有空槽就不动它，避免排序报错
            return a.transform.position.x.CompareTo(b.transform.position.x);
        });

        Refresh(true);
    }

    private void Update()
    {
        Refresh(false);
    }

    // force = true 时强制刷新一次（开局用）
    private void Refresh(bool force)
    {
        if (player == null) return;

        int count = player.AvailableBulletCount; // 池子里还剩几发
        if (!force && count == lastCount) return; // 数量没变就不动
        lastCount = count;

        // 从右往左隐藏：下标小于 count 的显示，其余关掉
        for (int i = 0; i < icons.Length; i++)
        {
            if (icons[i] != null) icons[i].SetActive(i < count);
        }
    }
}
