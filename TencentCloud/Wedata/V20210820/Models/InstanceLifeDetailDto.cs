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

namespace TencentCloud.Wedata.V20210820.Models
{
    using System.Collections.Generic;

    public class InstanceLifeDetailDto : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// **Instance status**
        /// - [0] indicates waiting for an event
        /// - [12] indicates waiting for upstream
        /// - [6, 7, 9, 10, 18] indicates waiting to run
        /// - [1, 19, 22] indicates running
        /// - [21] indicates skipped
        /// - [3] indicates failed retry
        /// - [8, 4, 5, 13] indicates failed
        /// - [2] indicates success
        /// </summary>
        [Newtonsoft.Json.JsonProperty("State")]
        public string State{ get; set; }

        /// <summary>
        /// Time when the status started
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// **Instance lifecycle stage status**
        /// 
        /// - WAIT_UPSTREAM indicates waiting for event/upstream status
        /// - WAIT_RUN indicates waiting for running status
        /// - RUNNING indicates running status
        /// - COMPLETE indicates final state - completed
        /// - FAILED indicates final state - failed retry
        /// - EXPIRED indicates final state - failed
        /// - SKIP_RUNNING indicates final state - branch skipped by upstream branch node
        /// - HISTORY indicates compatibility with historical instances before 2024-03-30. Instances after that date do not need to pay attention to this enum type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetailState")]
        public string DetailState{ get; set; }

        /// <summary>
        /// Time when the status ended
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "State", this.State);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "DetailState", this.DetailState);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
        }
    }
}

