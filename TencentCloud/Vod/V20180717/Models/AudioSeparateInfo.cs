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

namespace TencentCloud.Vod.V20180717.Models
{
    using System.Collections.Generic;

    public class AudioSeparateInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Audio separation control switch. Available values:
        /// <li>ON: enable audio separation;</li>
        /// <li>OFF: disables audio separation</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Switch")]
        public string Switch{ get; set; }

        /// <summary>
        /// Scenario type. Valid values:
        /// <li>normal: voice and background sound scenario</li>
        /// <li>music: singing accompaniment scenario</li>
        /// Default value: normal.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Output audio track. Available values:
        /// <li>vocal: output voice.</li>
        /// <li>background: Output background sound when the scenario is normal, and output accompaniment when the scenario is music</li>
        /// Default value: vocal.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Track")]
        public string Track{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Switch", this.Switch);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Track", this.Track);
        }
    }
}

