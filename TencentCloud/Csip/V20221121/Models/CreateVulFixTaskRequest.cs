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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class CreateVulFixTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>List of fix items. Each item specifies a vulnerability or KB patch and the hosts to fix.<br>Input parameter limit: Up to 100 items, with a total of no more than 5,000 instances.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FixItems")]
        public VulFixItem[] FixItems{ get; set; }

        /// <summary>
        /// <p>Member id of the organization account.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

        /// <summary>
        /// <p>Maximum fix time.<br>Unit: second.<br>Default value: 3600.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timeout")]
        public long? Timeout{ get; set; }

        /// <summary>
        /// <p>Whether to create a disk snapshot before the fix.<br>Default value: false.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateSnapshot")]
        public bool? CreateSnapshot{ get; set; }

        /// <summary>
        /// <p>Snapshot name. This parameter is valid only when CreateSnapshot is true. Input parameter limit: Up to 60 characters. If the name exceeds this limit, it will be automatically truncated.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SnapshotName")]
        public string SnapshotName{ get; set; }

        /// <summary>
        /// <p>Number of days to retain the snapshot. This parameter is valid only when CreateSnapshot is true.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SaveDays")]
        public long? SaveDays{ get; set; }

        /// <summary>
        /// <p>ID of the instance for which no snapshot is created.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkipSnapshotInstanceIds")]
        public string[] SkipSnapshotInstanceIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "FixItems.", this.FixItems);
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamSimple(map, prefix + "Timeout", this.Timeout);
            this.SetParamSimple(map, prefix + "CreateSnapshot", this.CreateSnapshot);
            this.SetParamSimple(map, prefix + "SnapshotName", this.SnapshotName);
            this.SetParamSimple(map, prefix + "SaveDays", this.SaveDays);
            this.SetParamArraySimple(map, prefix + "SkipSnapshotInstanceIds.", this.SkipSnapshotInstanceIds);
        }
    }
}

