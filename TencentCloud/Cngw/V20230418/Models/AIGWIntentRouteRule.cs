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

    public class AIGWIntentRouteRule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Intent code.</p><p>Enumeration values:</p><ul><li>Coder: code writing</li><li>Math: mathematical calculation</li><li>Translation: translation</li><li>Flash: quick Q&A</li><li>Complex: complex reasoning</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentCode")]
        public string IntentCode{ get; set; }

        /// <summary>
        /// <p>ModelService ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelServiceId")]
        public string ModelServiceId{ get; set; }

        /// <summary>
        /// <p>Intent ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentId")]
        public string IntentId{ get; set; }

        /// <summary>
        /// <p>Intent name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentName")]
        public string IntentName{ get; set; }

        /// <summary>
        /// <p>Standard model name corresponding to the target ModelServiceId in the current intent routing rule. An empty value indicates that it is not configured. It can be configured only for TIONE model services. A non-empty value can contain up to 256 bytes and supports Chinese characters, English letters, digits, underscores, and hyphens. It must start with a Chinese character, English letter, or digit. Different model APIs within the same gateway cannot use the same standard model name. If the same model service is configured in multiple places within the same model API, the standard model name must be consistent.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StandardModelName")]
        public string StandardModelName{ get; set; }

        /// <summary>
        /// <p>Secondary routing configuration for intent routing.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Target")]
        public AIGWIntentRouteTarget Target{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "IntentCode", this.IntentCode);
            this.SetParamSimple(map, prefix + "ModelServiceId", this.ModelServiceId);
            this.SetParamSimple(map, prefix + "IntentId", this.IntentId);
            this.SetParamSimple(map, prefix + "IntentName", this.IntentName);
            this.SetParamSimple(map, prefix + "StandardModelName", this.StandardModelName);
            this.SetParamObj(map, prefix + "Target.", this.Target);
        }
    }
}

