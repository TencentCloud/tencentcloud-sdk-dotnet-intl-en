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

namespace TencentCloud.Ckafka.V20190819.Models
{
    using System.Collections.Generic;

    public class CreateSystemMaintenanceTimeRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Id of the ckafka cluster instance</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>Continuous maintenance duration, 1-24 hours</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Duration")]
        public long? Duration{ get; set; }

        /// <summary>
        /// <p>Maintenance duration. The first digit represents Monday. 0 indicates no maintenance, and 1 indicates maintenance.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Week")]
        public long?[] Week{ get; set; }

        /// <summary>
        /// <p>Daily maintenance window start time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Duration", this.Duration);
            this.SetParamArraySimple(map, prefix + "Week.", this.Week);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
        }
    }
}

