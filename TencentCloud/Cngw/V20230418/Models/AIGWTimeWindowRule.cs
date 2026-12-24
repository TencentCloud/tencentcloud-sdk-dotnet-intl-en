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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class AIGWTimeWindowRule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Time window rule name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Time window rule priority. If not specified, the default value 100 is used.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Priority")]
        public long? Priority{ get; set; }

        /// <summary>
        /// <p>List of days when the rule takes effect. 1 indicates Monday and 7 indicates Sunday.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Weekdays")]
        public long?[] Weekdays{ get; set; }

        /// <summary>
        /// <p>Rule start time, in the format of HH:mm.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>Rule end time, in the format of HH:mm.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>Read-only. Indicates whether the current time in the gateway time zone matches the rule. This field is ignored when passed in a request.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentHit")]
        public bool? CurrentHit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Priority", this.Priority);
            this.SetParamArraySimple(map, prefix + "Weekdays.", this.Weekdays);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "CurrentHit", this.CurrentHit);
        }
    }
}

