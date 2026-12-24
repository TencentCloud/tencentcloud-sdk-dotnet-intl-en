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

    public class AIGWRouteSessionAffinityConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Whether to enable session affinity.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// <p>Affinity parameter type.</p><p>Enumeration values:</p><ul><li>header: Request header</li><li>consumer: Consumer</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionKeySource")]
        public string SessionKeySource{ get; set; }

        /// <summary>
        /// <p>Affinity validity period.</p><p>Unit: seconds (s)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TTLSeconds")]
        public long? TTLSeconds{ get; set; }

        /// <summary>
        /// <p>Request header parameter name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HeaderName")]
        public string HeaderName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "SessionKeySource", this.SessionKeySource);
            this.SetParamSimple(map, prefix + "TTLSeconds", this.TTLSeconds);
            this.SetParamSimple(map, prefix + "HeaderName", this.HeaderName);
        }
    }
}

