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

namespace TencentCloud.Dbbrain.V20210527.Models
{
    using System.Collections.Generic;

    public class SecLogExportTaskInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Async task Id.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AsyncRequestId")]
        public ulong? AsyncRequestId{ get; set; }

        /// <summary>
        /// Task start time.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// Task end time.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// Task creation time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// Task status.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// Task progress.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Progress")]
        public ulong? Progress{ get; set; }

        /// <summary>
        /// Exported log start time.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogStartTime")]
        public string LogStartTime{ get; set; }

        /// <summary>
        /// Exported log end time.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogEndTime")]
        public string LogEndTime{ get; set; }

        /// <summary>
        /// Total size of log files in KB.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalSize")]
        public ulong? TotalSize{ get; set; }

        /// <summary>
        /// List of risk levels. Valid values: `0` (no risk), `1` (low risk), `2` (medium risk), `3` (high risk).
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DangerLevels")]
        public ulong?[] DangerLevels{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AsyncRequestId", this.AsyncRequestId);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Progress", this.Progress);
            this.SetParamSimple(map, prefix + "LogStartTime", this.LogStartTime);
            this.SetParamSimple(map, prefix + "LogEndTime", this.LogEndTime);
            this.SetParamSimple(map, prefix + "TotalSize", this.TotalSize);
            this.SetParamArraySimple(map, prefix + "DangerLevels.", this.DangerLevels);
        }
    }
}

