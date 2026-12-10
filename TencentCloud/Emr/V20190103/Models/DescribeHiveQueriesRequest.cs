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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class DescribeHiveQueriesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Cluster ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Start time (s).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public ulong? StartTime{ get; set; }

        /// <summary>
        /// End time (s). The difference between the values of EndTime and StartTime cannot exceed 86,400 seconds (one day).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public ulong? EndTime{ get; set; }

        /// <summary>
        /// Starting offset for pages, starting from 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// Number of entries per page. Value range: [1, 100].
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// Execution status, for example, ERROR.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("State")]
        public string[] State{ get; set; }

        /// <summary>
        /// Time point earlier than the end time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTimeGte")]
        public ulong? EndTimeGte{ get; set; }

        /// <summary>
        /// Time point later than the end time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTimeLte")]
        public ulong? EndTimeLte{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamArraySimple(map, prefix + "State.", this.State);
            this.SetParamSimple(map, prefix + "EndTimeGte", this.EndTimeGte);
            this.SetParamSimple(map, prefix + "EndTimeLte", this.EndTimeLte);
        }
    }
}

