using System.Collections.Generic;
using System.Linq;
using RabbitDog.UIExtensions;
using UnityEngine;
using UnityEngine.Pool;

namespace WholeMart.UI
{
    public class LobbyPage_Pack : LobbyPageBase
    {
        [SerializeField] private CellPack originalItem;
        [SerializeField] private TableView tableView;
        [SerializeField] private GameObject goBtnMoveUp;
        [SerializeField] private GameObject goBtnMoveDown;

        private readonly List<SpecPack> _listData = new();

        private ObjectPool<GameObject> tableViewPool;

        private GameObject OnGetTableViewCellItem(int idx)
        {
            var go = tableViewPool.Get();
            var slot = go.GetComponent<CellPack>();
            slot.SetData(_listData[idx]);
            return slot.CachedGo;
        }

        private void OnReleaseTableViewCellItem(int idx, GameObject obj)
        {
            tableViewPool.Release(obj);
        }

        private Vector2 OnGetTableViewCellItemSize(int idx)
        {
            return originalItem.CachedRectTr.rect.size;
        }

        private int OnGetTotalTableViewCellItemCount()
        {
            return _listData.Count;
        }

        private void Awake()
        {
            tableView.OnGetTotalCellItemCount += OnGetTotalTableViewCellItemCount;
            tableView.OnGetCellItemSize += OnGetTableViewCellItemSize;
            tableView.OnReleaseCellItem += OnReleaseTableViewCellItem;
            tableView.OnGetCellItem += OnGetTableViewCellItem;

            tableViewPool = new ObjectPool<GameObject>(
                () =>
                {
                    var go = Instantiate(originalItem.CachedGo, tableView.content);
                    return go;
                },
                obj => obj.SetActive(true),
                obj => obj.SetActive(false),
                Destroy,
                false
            );

            originalItem.CachedGo.SetActive(false);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            tableView.OnGetTotalCellItemCount -= OnGetTotalTableViewCellItemCount;
            tableView.OnGetCellItemSize -= OnGetTableViewCellItemSize;
            tableView.OnReleaseCellItem -= OnReleaseTableViewCellItem;
            tableView.OnGetCellItem -= OnGetTableViewCellItem;
            tableViewPool.Dispose();
        }

        public override void OnEnter()
        {
            base.OnEnter();

            _listData.Clear();
            _listData.AddRange(SpecDataManager.Instance.SpecPack.All);
            var clearedStage = UserDataManager.Instance.GetStageData().ClearedStage;
            var clearedNextStage = clearedStage + 1;

            var idx = _listData.FindIndex(x => x.stage_start <= clearedNextStage && clearedNextStage <= x.stage_end);
            tableView.RefreshAll(true, idx, 0.5f);
        }

        private void LateUpdate()
        {
            var items = tableView.content.GetComponentsInChildren<CellPack>();

            bool hasFirst = items.Any(x => x.Spec == _listData[0]);
            bool hasLast = items.Any(x => x.Spec == _listData[^1]);

            goBtnMoveDown.SetActive(!hasFirst);
            goBtnMoveUp.SetActive(!hasLast);
        }

        public void OnClickMoveUp()
        {
            tableView.FocusItem(_listData.Count - 1);
        }

        public void OnClickMoveDown()
        {
            tableView.FocusItem(0);
        }
    }   
}
