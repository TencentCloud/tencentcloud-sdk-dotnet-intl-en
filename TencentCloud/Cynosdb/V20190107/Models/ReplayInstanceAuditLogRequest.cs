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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class ReplayInstanceAuditLogRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Source cluster id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceClusterId")]
        public string SourceClusterId{ get; set; }

        /// <summary>
        /// Source instance ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceInstanceId")]
        public string SourceInstanceId{ get; set; }

        /// <summary>
        /// Target cluster ID.
        /// The target cluster must be a cluster cloned from the original cluster within three days.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetClusterId")]
        public string TargetClusterId{ get; set; }

        /// <summary>
        /// Target instance ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetInstanceId")]
        public string TargetInstanceId{ get; set; }

        /// <summary>
        /// userName. A userName with the host as % is required.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetUserName")]
        public string TargetUserName{ get; set; }

        /// <summary>
        /// Password.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetPassword")]
        public string TargetPassword{ get; set; }

        /// <summary>
        /// Start time. Time format: yyyy-DD-mm hh:mm:ss
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// End time. Time format: yyyy-DD-mm hh:mm:ss
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SourceClusterId", this.SourceClusterId);
            this.SetParamSimple(map, prefix + "SourceInstanceId", this.SourceInstanceId);
            this.SetParamSimple(map, prefix + "TargetClusterId", this.TargetClusterId);
            this.SetParamSimple(map, prefix + "TargetInstanceId", this.TargetInstanceId);
            this.SetParamSimple(map, prefix + "TargetUserName", this.TargetUserName);
            this.SetParamSimple(map, prefix + "TargetPassword", this.TargetPassword);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
        }
    }
}

