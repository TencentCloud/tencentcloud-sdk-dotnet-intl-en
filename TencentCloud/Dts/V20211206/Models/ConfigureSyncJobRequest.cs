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

    public class ConfigureSyncJobRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Sync task instance ID in the format of `sync-werwfs23`, which is used to identify a sync task.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobId")]
        public string JobId{ get; set; }

        /// <summary>
        /// Source database access type. Valid values: `cdb` (database); `cvm` (self-build on CVM); `vpc` (VPC); `extranet` (public network); `vpncloud` (VPN access); `dcg` (Direct Connect); `ccn` (CCN); `intranet` (intranet). Note that the valid values are subject to the current link.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcAccessType")]
        public string SrcAccessType{ get; set; }

        /// <summary>
        /// Target database access type. Valid values: `cdb` (database); `cvm` (self-build on CVM); `vpc` (VPC); `extranet` (public network); `vpncloud` (VPN access); `dcg` (Direct Connect); `ccn` (CCN); `intranet` (intranet); `ckafka` (CKafka instance). Note that the valid values are subject to the current link.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DstAccessType")]
        public string DstAccessType{ get; set; }

        /// <summary>
        /// Information of synced database/table objects
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Objects")]
        public Objects Objects{ get; set; }

        /// <summary>
        /// Sync task name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobName")]
        public string JobName{ get; set; }

        /// <summary>
        /// Enumerated values: `liteMode`: Lite mode; `fullMode`: Standard mode
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobMode")]
        public string JobMode{ get; set; }

        /// <summary>
        /// Running mode. Valid values: `Immediate`, `Timed`. Default value: `Immediate`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunMode")]
        public string RunMode{ get; set; }

        /// <summary>
        /// Expected start time in the format of "2006-01-02 15:04:05", which is required if `RunMode` is `Timed`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpectRunTime")]
        public string ExpectRunTime{ get; set; }

        /// <summary>
        /// Source database information. This parameter only applies to single-node databases, and `SrcNodeType` must be `single`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcInfo")]
        public Endpoint SrcInfo{ get; set; }

        /// <summary>
        /// Source database information. This parameter is valid for multi-node databases, and the value of `SrcNodeType` must be `cluster`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcInfos")]
        public SyncDBEndpointInfos SrcInfos{ get; set; }

        /// <summary>
        /// Enumerated values: `single` (for single-node source database), `cluster` (for multi-node source database).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcNodeType")]
        public string SrcNodeType{ get; set; }

        /// <summary>
        /// Target database information. This parameter is used by single-node databases.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DstInfo")]
        public Endpoint DstInfo{ get; set; }

        /// <summary>
        /// Target database information. This parameter is valid for multi-node databases, and the value of `DstNodeType` must be `cluster`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DstInfos")]
        public SyncDBEndpointInfos DstInfos{ get; set; }

        /// <summary>
        /// Enumerated values: `single` (for single-node target database), `cluster` (for multi-node target database).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DstNodeType")]
        public string DstNodeType{ get; set; }

        /// <summary>
        /// Sync task options. The `RateLimitOption` option cannot take effect currently. To modify the speed limit settings, use the `ModifySyncRateLimit` API.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Options")]
        public Options Options{ get; set; }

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
            this.SetParamSimple(map, prefix + "SrcAccessType", this.SrcAccessType);
            this.SetParamSimple(map, prefix + "DstAccessType", this.DstAccessType);
            this.SetParamObj(map, prefix + "Objects.", this.Objects);
            this.SetParamSimple(map, prefix + "JobName", this.JobName);
            this.SetParamSimple(map, prefix + "JobMode", this.JobMode);
            this.SetParamSimple(map, prefix + "RunMode", this.RunMode);
            this.SetParamSimple(map, prefix + "ExpectRunTime", this.ExpectRunTime);
            this.SetParamObj(map, prefix + "SrcInfo.", this.SrcInfo);
            this.SetParamObj(map, prefix + "SrcInfos.", this.SrcInfos);
            this.SetParamSimple(map, prefix + "SrcNodeType", this.SrcNodeType);
            this.SetParamObj(map, prefix + "DstInfo.", this.DstInfo);
            this.SetParamObj(map, prefix + "DstInfos.", this.DstInfos);
            this.SetParamSimple(map, prefix + "DstNodeType", this.DstNodeType);
            this.SetParamObj(map, prefix + "Options.", this.Options);
            this.SetParamSimple(map, prefix + "AutoRetryTimeRangeMinutes", this.AutoRetryTimeRangeMinutes);
        }
    }
}

