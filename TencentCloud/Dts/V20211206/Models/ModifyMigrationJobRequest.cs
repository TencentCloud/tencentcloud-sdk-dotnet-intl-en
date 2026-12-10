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

namespace TencentCloud.Dts.V20211206.Models
{
    using System.Collections.Generic;

    public class ModifyMigrationJobRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Task ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobId")]
        public string JobId{ get; set; }

        /// <summary>
        /// Running mode. Valid values: `immediate`, `timed`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunMode")]
        public string RunMode{ get; set; }

        /// <summary>
        /// Migration task configuration options, which describe how the task performs migration. The `RateLimitOption` option cannot be configured. To modify the speed limit settings of the task, use the `ModifyMigrateRateLimit` API after the task starts running.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MigrateOption")]
        public MigrateOption MigrateOption{ get; set; }

        /// <summary>
        /// Source instance information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcInfo")]
        public DBEndpointInfo SrcInfo{ get; set; }

        /// <summary>
        /// Target instance information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DstInfo")]
        public DBEndpointInfo DstInfo{ get; set; }

        /// <summary>
        /// Migration task name, which can contain up to 128 characters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobName")]
        public string JobName{ get; set; }

        /// <summary>
        /// Expected start time in the format of "2006-01-02 15:04:05", which is required if `RunMode` is `timed`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpectRunTime")]
        public string ExpectRunTime{ get; set; }

        /// <summary>
        /// Tag information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public TagItem[] Tags{ get; set; }

        /// <summary>
        /// Automatic retry time, which can be set to 5-720 minutes. 0 indicates that retry is disabled.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRetryTimeRangeMinutes")]
        public long? AutoRetryTimeRangeMinutes{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "JobId", this.JobId);
            this.SetParamSimple(map, prefix + "RunMode", this.RunMode);
            this.SetParamObj(map, prefix + "MigrateOption.", this.MigrateOption);
            this.SetParamObj(map, prefix + "SrcInfo.", this.SrcInfo);
            this.SetParamObj(map, prefix + "DstInfo.", this.DstInfo);
            this.SetParamSimple(map, prefix + "JobName", this.JobName);
            this.SetParamSimple(map, prefix + "ExpectRunTime", this.ExpectRunTime);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "AutoRetryTimeRangeMinutes", this.AutoRetryTimeRangeMinutes);
        }
    }
}

