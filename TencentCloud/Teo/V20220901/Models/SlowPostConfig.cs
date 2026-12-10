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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class SlowPostConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Switch. Valid values:
        /// <li>`on`: Enable;</li>
        /// <li>off: Disable.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Switch")]
        public string Switch{ get; set; }

        /// <summary>
        /// First packet configuration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstPartConfig")]
        public FirstPartConfig FirstPartConfig{ get; set; }

        /// <summary>
        /// Basic configuration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SlowRateConfig")]
        public SlowRateConfig SlowRateConfig{ get; set; }

        /// <summary>
        /// Handling action for slow attacks. Valid values:
        /// <li>monitor: observation;</li>
        /// <li>drop: block.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Action")]
        public string Action{ get; set; }

        /// <summary>
        /// Rule Id.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public ulong? RuleId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Switch", this.Switch);
            this.SetParamObj(map, prefix + "FirstPartConfig.", this.FirstPartConfig);
            this.SetParamObj(map, prefix + "SlowRateConfig.", this.SlowRateConfig);
            this.SetParamSimple(map, prefix + "Action", this.Action);
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
        }
    }
}

