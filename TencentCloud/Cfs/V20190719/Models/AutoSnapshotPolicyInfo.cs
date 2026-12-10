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

namespace TencentCloud.Cfs.V20190719.Models
{
    using System.Collections.Generic;

    public class AutoSnapshotPolicyInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Snapshot policy ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoSnapshotPolicyId")]
        public string AutoSnapshotPolicyId{ get; set; }

        /// <summary>
        /// Snapshot policy name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyName")]
        public string PolicyName{ get; set; }

        /// <summary>
        /// Snapshot policy creation time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreationTime")]
        public string CreationTime{ get; set; }

        /// <summary>
        /// Number of Associated File Systems
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSystemNums")]
        public ulong? FileSystemNums{ get; set; }

        /// <summary>
        /// Day of the week for scheduled snapshot backups. This parameter is mutually exclusive with DayOfMonth and IntervalDays.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DayOfWeek")]
        public string DayOfWeek{ get; set; }

        /// <summary>
        /// Hour for scheduled snapshot backups
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Hour")]
        public string Hour{ get; set; }

        /// <summary>
        /// Whether the scheduled snapshot feature is activated. 1 indicates activated; 0 indicates not activated.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsActivated")]
        public ulong? IsActivated{ get; set; }

        /// <summary>
        /// Next snapshot trigger time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NextActiveTime")]
        public string NextActiveTime{ get; set; }

        /// <summary>
        /// Snapshot policy status. available indicates that the snapshot policy is in a normal state. This is the only status.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// Account ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public ulong? AppId{ get; set; }

        /// <summary>
        /// Retention period.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AliveDays")]
        public ulong? AliveDays{ get; set; }

        /// <summary>
        /// Region.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionName")]
        public string RegionName{ get; set; }

        /// <summary>
        /// File System Information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSystems")]
        public FileSystemByPolicy[] FileSystems{ get; set; }

        /// <summary>
        /// Day of the month for scheduled snapshot backups. This parameter is mutually exclusive with DayOfWeek and IntervalDays.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DayOfMonth")]
        public string DayOfMonth{ get; set; }

        /// <summary>
        /// Interval in days for scheduled snapshots. The parameter range is 1-365 days. This parameter is mutually exclusive with DayOfMonth and DayOfWeek.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntervalDays")]
        public ulong? IntervalDays{ get; set; }

        /// <summary>
        /// Retention period of cross-region snapshot replication, in days.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrossRegionsAliveDays")]
        public ulong? CrossRegionsAliveDays{ get; set; }

        /// <summary>
        /// Snapshot policy tag
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public TagInfo[] Tags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AutoSnapshotPolicyId", this.AutoSnapshotPolicyId);
            this.SetParamSimple(map, prefix + "PolicyName", this.PolicyName);
            this.SetParamSimple(map, prefix + "CreationTime", this.CreationTime);
            this.SetParamSimple(map, prefix + "FileSystemNums", this.FileSystemNums);
            this.SetParamSimple(map, prefix + "DayOfWeek", this.DayOfWeek);
            this.SetParamSimple(map, prefix + "Hour", this.Hour);
            this.SetParamSimple(map, prefix + "IsActivated", this.IsActivated);
            this.SetParamSimple(map, prefix + "NextActiveTime", this.NextActiveTime);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "AliveDays", this.AliveDays);
            this.SetParamSimple(map, prefix + "RegionName", this.RegionName);
            this.SetParamArrayObj(map, prefix + "FileSystems.", this.FileSystems);
            this.SetParamSimple(map, prefix + "DayOfMonth", this.DayOfMonth);
            this.SetParamSimple(map, prefix + "IntervalDays", this.IntervalDays);
            this.SetParamSimple(map, prefix + "CrossRegionsAliveDays", this.CrossRegionsAliveDays);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
        }
    }
}

