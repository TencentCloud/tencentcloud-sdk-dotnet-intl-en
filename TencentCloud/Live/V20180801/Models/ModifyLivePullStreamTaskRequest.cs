/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Live.V20180801.Models
{
    using System.Collections.Generic;

    public class ModifyLivePullStreamTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The task ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// The operator.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operator")]
        public string Operator{ get; set; }

        /// <summary>
        /// The source URL(s).
        /// If `SourceType` is `PullLivePushLive`, you can specify only one source URL.
        /// If `SourceType` is `PullVodPushLive`, you can specify at most 30 source URLs.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceUrls")]
        public string[] SourceUrls{ get; set; }

        /// <summary>
        /// The start time.
        /// It must be in UTC format.
        /// Example: 2019-01-08T10:00:00Z.
        /// Note: Beijing time is 8 hours ahead of UTC. The [ISO 8601 format](https://intl.cloud.tencent.com/document/product/266/11732#iso-date-format) is used.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// The end time. Notes:
        /// 1. The end time must be later than the start time.
        /// 2. The end time and start time must be later than the current time.
        /// 3. The end time and start time must be less than seven days apart.
        /// It must be in UTC format.
        /// Example: 2019-01-08T10:00:00Z.
        /// Note: Beijing time is 8 hours ahead of UTC. The [ISO 8601 format](https://intl.cloud.tencent.com/document/product/266/11732#iso-date-format) is used.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// The number of times to loop video files.
        /// -1: Loop indefinitely
        /// 0: Do not loop
        /// > 0: The number of loop times. A task will end either when the videos are looped for the specified number of times or at the specified task end time, whichever is earlier.
        /// This parameter is valid only if the source is video files.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VodLoopTimes")]
        public long? VodLoopTimes{ get; set; }

        /// <summary>
        /// The behavior after the source video files (`SourceUrls`) are changed.
        /// ImmediateNewSource: Play the new videos immediately
        /// ContinueBreakPoint: Finish the current video first and then pull from the new source.
        /// This parameter is valid only if the source is video files.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VodRefreshType")]
        public string VodRefreshType{ get; set; }

        /// <summary>
        /// Whether to enable or pause the task. Valid values:
        /// enable
        /// pause
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// The events to listen for. If you do not pass this parameter, all events will be listened for.
        /// TaskStart: Callback for starting a task
        /// TaskExit: Callback for ending a task
        /// VodSourceFileStart: Callback for starting to pull from video files
        /// VodSourceFileFinish: Callback for stopping pulling from video files
        /// ResetTaskConfig: Callback for modifying a task
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallbackEvents")]
        public string[] CallbackEvents{ get; set; }

        /// <summary>
        /// A custom callback URL.
        /// Callbacks will be sent to this URL.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallbackUrl")]
        public string CallbackUrl{ get; set; }

        /// <summary>
        /// The index of the video to start from.
        /// The value of this parameter cannot be smaller than 1 or larger than the number of elements in `SourceUrls`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileIndex")]
        public long? FileIndex{ get; set; }

        /// <summary>
        /// The playback offset (seconds).
        /// Notes:
        /// 1. This parameter should be used together with `FileIndex`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OffsetTime")]
        public long? OffsetTime{ get; set; }

        /// <summary>
        /// The remarks for the task.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Comment")]
        public string Comment{ get; set; }

        /// <summary>
        /// The backup source type.
        /// PullLivePushLive: Live streaming
        /// PullVodPushLive: Video files
        /// Notes:
        /// 1. Backup sources are supported only if the primary source type is live streaming.
        /// 2. Leaving this parameter empty will reset the backup source.
        /// 3. When pull from the primary source is interrupted, the system will pull from the backup source.
        /// 4. If the backup source is a video file, each time the video is finished, the system will check if the primary source is recovered and will switch back if it is.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupSourceType")]
        public string BackupSourceType{ get; set; }

        /// <summary>
        /// The URL of the backup source.
        /// You can specify only one backup source URL.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupSourceUrl")]
        public string BackupSourceUrl{ get; set; }

        /// <summary>
        /// The information of watermarks to add.
        /// Notes:
        /// 1. You can add up to four watermarks to different locations of the video.
        /// 2. Make sure you use publicly accessible URLs for the watermark images.
        /// 3. Supported image formats include PNG and JPG.
        /// 4. If you change the watermark configuration of a task whose source is a list of video files, the new configuration will take effect for the next file in the list.
        /// 5. If you change the watermark configuration of a task whose source is a live stream, the new configuration will take effect immediately.
        /// 6. If you want to stop using watermarks, pass in an empty array.
        /// 7. Currently, animated watermarks are not supported.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WatermarkList")]
        public PullPushWatermarkInfo[] WatermarkList{ get; set; }

        /// <summary>
        /// Whether to use local mode when the source type is video files. The default is `0`.
        /// 0: Do not use local mode
        /// 1: Use local mode
        /// Note: If you enable local mode, MP4 files will be downloaded to local storage, and the local files will be used for push. This ensures more reliable push. Pushing a local file will incur additional fees.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VodLocalMode")]
        public long? VodLocalMode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "Operator", this.Operator);
            this.SetParamArraySimple(map, prefix + "SourceUrls.", this.SourceUrls);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "VodLoopTimes", this.VodLoopTimes);
            this.SetParamSimple(map, prefix + "VodRefreshType", this.VodRefreshType);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArraySimple(map, prefix + "CallbackEvents.", this.CallbackEvents);
            this.SetParamSimple(map, prefix + "CallbackUrl", this.CallbackUrl);
            this.SetParamSimple(map, prefix + "FileIndex", this.FileIndex);
            this.SetParamSimple(map, prefix + "OffsetTime", this.OffsetTime);
            this.SetParamSimple(map, prefix + "Comment", this.Comment);
            this.SetParamSimple(map, prefix + "BackupSourceType", this.BackupSourceType);
            this.SetParamSimple(map, prefix + "BackupSourceUrl", this.BackupSourceUrl);
            this.SetParamArrayObj(map, prefix + "WatermarkList.", this.WatermarkList);
            this.SetParamSimple(map, prefix + "VodLocalMode", this.VodLocalMode);
        }
    }
}

