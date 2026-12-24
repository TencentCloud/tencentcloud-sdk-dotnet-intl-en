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

    public class AIGWAutoRouteRule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Target model service ID. It must belong to ListModelServiceId of this model API.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelServiceId")]
        public string ModelServiceId{ get; set; }

        /// <summary>
        /// <p>Built-in intent code. Use either this parameter or IntentId.</p><p>Enumeration values:</p><ul><li>Coder: Code writing</li><li>Math: Mathematical calculation</li><li>Translation: Translation</li><li>Flash: Quick Q&A</li><li>Complex: Complex reasoning</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentCode")]
        public string IntentCode{ get; set; }

        /// <summary>
        /// <p>Custom intent ID. Use either this parameter or IntentCode.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentId")]
        public string IntentId{ get; set; }

        /// <summary>
        /// <p>Display name of the intent. Returned only in query responses and ignored during saving.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentName")]
        public string IntentName{ get; set; }

        /// <summary>
        /// <p>Name of the target model service. Returned only in query responses and ignored during saving.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelServiceName")]
        public string ModelServiceName{ get; set; }

        /// <summary>
        /// <p>Current specified model name of the target service. Returned only in query responses and ignored during saving.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// <p>Rule source. If not specified, Manual is saved. Valid values: Recommend (intelligent recommendation) and Manual (manually added).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ModelServiceId", this.ModelServiceId);
            this.SetParamSimple(map, prefix + "IntentCode", this.IntentCode);
            this.SetParamSimple(map, prefix + "IntentId", this.IntentId);
            this.SetParamSimple(map, prefix + "IntentName", this.IntentName);
            this.SetParamSimple(map, prefix + "ModelServiceName", this.ModelServiceName);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "Source", this.Source);
        }
    }
}

