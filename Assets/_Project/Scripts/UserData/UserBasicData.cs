using MemoryPack;
using RabbitDog.CypherPrefs;

namespace WholeMart
{
    [MemoryPackable]
    public sealed partial class UserBasicData
    {
        #region field - serialized

        //닉네임 관련
        public string _nickName;                                       // 닉네임

        //프로필 관련
        public int _avatarId;                                // 아바타 아이디
        public int _frameId;                                 // 프레임 아이디
        public long _lastUploadProfilePictureTimeSec;        // 마지막 프로필 사진 업로드 시간
        public bool _isUploadProfileIdx;                               // 프로필 인덱스 업로드 여부
        public bool _isUploadProfilePicture;                           // 프로필 사진 업로드 여부

        //광고 관련
        public int _adStagePlayCount;                        // 광고를 위한 스테이지 플레이 횟수 (재접속 시 초기화)
        public int _adWatchCount;                            // 광고 시청 횟수
        public long _lastAdTimeSec;                          // 마지막 광고 시청 시간 (재접속 시 초기화)
        public bool _isShowAdChoice;                                   // 광고 선택 팝업 노출 여부

        //콘텐츠 리셋 관련
        public long _lastLoginTimeSec;                       // 마지막 로그인 시간
        public long _lastWeeklyResetTimeSec;                 // 마지막 주간 리셋 시간
        public long _lastMonthlyResetTimeSec;                // 마지막 월간 리셋 시간

        //기타
        public long _totalPlaySec;                           // 총 플레이 시간
        public long _lastSessionSec;                         // 세션 유지한 마지막 타임스탬프
        public long _lastLogInAppEventSendTimeSec;           // 마지막 로그인 앱 이벤트 전송 시간
        public int _totalSessionCount;                       // 총 세션 수
        public int _dailyVisitCount;                         // 일일 방문 수
        public int _extraTryCount;                           // 추가 도전 횟수
        public bool _isShowReview;                                     // 리뷰 표시 여부
        public bool _isAdRemoved;                                      // 광고 제거 여부
        public bool _isNotFirstSession;                                // AppsFlyer 첫 세션 여부
        public bool _isSendD0;                                         // AppsFlyer D0리텐션 Send 여부
        public bool _isSendD1;                                         // AppsFlyer D1리텐션 Send 여부
        public bool _isSendD2;                                         // AppsFlyer D2리텐션 Send 여부

        //프로필 통계
        public long _appFirstDay;                            // 앱 첫 실행 날짜
        public int _firstTryWins;                            // 첫 시도 클리어 횟수
        public int _maxWinStreak;                            // 최대 연승 횟수
        public int _winStreak;                               // 연승 카운트 1스테이지 부터 체크.
        public int _competitionWinCount;                     // 물류창고 우승 횟수
        public int _heartGiveCount;                          // 팀 동료에게 하트 준 횟수

        public int _levelBoxCount;                           // 레벨 박스 진행도
        public int _levelBoxStep;                            // 레벨 박스 단계

        #endregion
    }

    public class UserBasicDataContainer : UserDataContainerBase<UserBasicData>
    {
        public long LastLoginTimeSec => data._lastLoginTimeSec;
        public long LastWeeklyResetTimeSec => data._lastWeeklyResetTimeSec;
        public long LastMonthlyResetTimeSec => data._lastMonthlyResetTimeSec;
        public long TotalPlaySec => data._totalPlaySec;
        public long LastLogInAppEventSendTimeSec => data._lastLogInAppEventSendTimeSec;
        public int TotalSessionCount => data._totalSessionCount;
        public int DailyVisitCount => data._dailyVisitCount;
        public int AvatarId => data._avatarId;
        public int FrameId => data._frameId;
        public int ExtraTryCount => data._extraTryCount;
        public int AdStagePlayCount => data._adStagePlayCount;
        public int AdWatchCount => data._adWatchCount;
        public long LastAdTimeSec => data._lastAdTimeSec;
        public bool IsShowAdChoice => data._isShowAdChoice;
        public long LastUploadProfilePictureTimeSec => data._lastUploadProfilePictureTimeSec;
        public bool IsUploadProfilePicture => data._isUploadProfilePicture;
        public bool IsShowReview => data._isShowReview;
        public bool IsAdRemoved => data._isAdRemoved;
        public long AppFirstDay => data._appFirstDay;
        public int FirstTryWins => data._firstTryWins;
        public int MaxWinStreak => data._maxWinStreak;
        public int WinStreak => data._winStreak;
        public int CompetitionWinCount => data._competitionWinCount;
        public int LevelBoxCount => data._levelBoxCount;
        public int LevelBoxStep => data._levelBoxStep == 0 ? 1 : data._levelBoxStep;
        public int HeartGiveCount => data._heartGiveCount;
        public override string PreferenceKey => "UserBasicData";
        
        #region IPlayerDataBase

        public override void InitData()
        {
            Load();
            if (data == null)
            {
                data = new UserBasicData();
                if (data._avatarId == 0)
                {
                    data._avatarId = 1001;
                }

                if (data._frameId == 0)
                {
                    data._frameId = 2001;
                }
                
                TimeSystem.OnSecond += AddTotalPlaySec;

                if (data._appFirstDay == 0)
                    data._appFirstDay = TimeSystem.Instance.CurrentUnixTimestamp;
            }
        }

        public void CreateData()
        {
            data._appFirstDay = TimeSystem.Instance.CurrentUnixTimestamp;
        }

        #endregion IPlayerDataBase


        #region 닉네임

        internal string GetNickName()
        {
            return string.IsNullOrEmpty(data._nickName) ? $"Player_" : data._nickName;
        }

        internal string GetRawNickName()
        {
            return data._nickName;
        }

        internal void SetNickName(string nickName)
        {
            data._nickName = nickName;
            isDirty = true;

            // OnProfileChanged.Dispatch();
        }

        #endregion


        #region 프로필

        internal void SetAvatarId(int avatarId)
        {
            data._avatarId = avatarId;
            data._isUploadProfileIdx = false;
            isDirty = true;

            // OnProfileChanged.Dispatch();
        }

        internal void SetFrameId(int frameId)
        {
            data._frameId = frameId;
            data._isUploadProfileIdx = false;
            isDirty = true;
        }

        internal void DisableUploadProfilePicture()
        {
            data._isUploadProfilePicture = false;
            isDirty = true;
        }

        internal void EnableUploadProfilePicture(long lastUploadProfilePictureTimeSec)
        {
            data._isUploadProfilePicture = true;
            data._lastUploadProfilePictureTimeSec = lastUploadProfilePictureTimeSec;
            isDirty = true;
        }

        internal void AddWinStreak()
        {
            data._winStreak++;
            if (data._maxWinStreak < data._winStreak)
                data._maxWinStreak = data._winStreak;
            isDirty = true;
        }
        internal void ResetWinStreak()
        {
            data._winStreak = 0;
            isDirty = true;
        }

        internal void AddFirstTryWins()
        {
            data._firstTryWins++;
            isDirty = true;
        }

        internal void AddCompetitionWinCount()
        {
            data._competitionWinCount++;
            isDirty = true;
        }

        internal void AddHeartGiveCount()
        {
            data._heartGiveCount++;
            isDirty = true;
        }

        #endregion


        #region 광고

        internal void AddAdStagePlayCount()
        {
            data._adStagePlayCount++;
            isDirty = true;
        }

        internal void AddAdWatchCount()
        {
            data._adWatchCount++;
            isDirty = true;
        }

        internal void ResetFirstSessionAdData()
        {
            //이전 접속과 30분의 격차가 있을 경우 광고 리셋
            // if (_lastAdTimeSec != 0 && TimeSystem.Inst.CurrentUnixTimestamp - 60 * 30 >= data._lastAdTimeSec)
            {
                data._adStagePlayCount = 0;
                data._lastAdTimeSec = TimeSystem.Instance.CurrentUnixTimestamp;
                isDirty = true;
            }
        }

        internal void ResetAdData()
        {
            data._adStagePlayCount = 0;
            data._lastAdTimeSec = TimeSystem.Instance.CurrentUnixTimestamp;
            isDirty = true;
        }

        internal void SetAdRemoved()
        {
            data._isAdRemoved = true;
            isDirty = true;
        }

        internal void SetIsShowAdChoice()
        {
            data._isShowAdChoice = true;
            isDirty = true;
        }

        #endregion


        #region public

        internal void SetLastLoginTimeSec(long lastLoginTimeSec)
        {
            data._lastLoginTimeSec = lastLoginTimeSec;
            isDirty = true;
        }

        internal void SetLastWeeklyResetTimeSec(long lastWeeklyResetTimeSec)
        {
            data._lastWeeklyResetTimeSec = lastWeeklyResetTimeSec;
            isDirty = true;
        }

        internal void SetLastMonthlyResetTimeSec(long lastMonthlyResetTimeSec)
        {
            data._lastMonthlyResetTimeSec = lastMonthlyResetTimeSec;
            isDirty = true;
        }

        internal void AddTotalPlaySec()
        {
            data._totalPlaySec++;
            data._lastSessionSec = TimeSystem.Instance.CurrentUnixTimestamp;
            isDirty = true;
        }

        internal void AddTotalSessionCount()
        {
            data._totalSessionCount++;
            isDirty = true;
        }

        internal void AddDailyVisitCount()
        {
            data._dailyVisitCount++;
            isDirty = true;
        }

        internal void AddExtraTryCount()
        {
            data._extraTryCount++;
            isDirty = true;
        }

        internal void SetIsShowReview()
        {
            data._isShowReview = true;
            isDirty = true;
        }

        internal void SetLastLogInAppEventSendTimeSec()
        {
            data._lastLogInAppEventSendTimeSec = TimeSystem.Instance.CurrentUnixTimestampUtc10;
            isDirty = true;
        }
        
        internal void AddLevelBoxCount(int count)
        {
            data._levelBoxCount += count;
            isDirty = true;
        }

        internal void SetLevelBoxStep(int step)
        {
            data._levelBoxStep = step;
            isDirty = true;
        }

        internal void CheckSendRetentionEvent()
        {
            if (!data._isNotFirstSession)
            {
                data._isNotFirstSession = true;
                isDirty = true;
                return;
            }

            var oneDay = 60 * 60 * 24;
            var twoDays = oneDay * 2;
            var threeDays = oneDay * 3;
            var diffSecond = TimeSystem.Instance.CurrentUnixTimestamp - data._appFirstDay;
            if (!data._isSendD0 && diffSecond <= oneDay)
            {
                data._isSendD0 = true;
                isDirty = true;
                AppsflyerManager.Instance.SendRetentionEvent(0);
            }
            if (!data._isSendD1 && diffSecond > oneDay && diffSecond <= twoDays)
            {
                data._isSendD1 = true;
                isDirty = true;
                AppsflyerManager.Instance.SendRetentionEvent(1);
            }
            if (!data._isSendD2 && diffSecond > twoDays && diffSecond <= threeDays)
            {
                data._isSendD2 = true;
                isDirty = true;
                AppsflyerManager.Instance.SendRetentionEvent(2);
            }
        }

        #endregion


        #region private

        #endregion
    }
}
