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

    public class AIGWTokenLengthRoute : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Default tokenizer encoder.</p><p>Enumeration values:</p><ul><li>o200k_base: OpenApi o200k_base</li><li>cl100k_base: OpenApi cl100k_base</li><li>p50k_base: OpenApi p50k_base</li><li>r50k_base: OpenApi r50k_base</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultEncodingName")]
        public string DefaultEncodingName{ get; set; }

        /// <summary>
        /// <p>Default secondary route to be executed when token counting fails, rules are empty, or no rules are matched (currently only one specified model route can be selected).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultTarget")]
        public AIGWLLMModelServiceSubRoute DefaultTarget{ get; set; }

        /// <summary>
        /// <p>Rule.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rules")]
        public AIGWTokenLengthRouteRule[] Rules{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DefaultEncodingName", this.DefaultEncodingName);
            this.SetParamObj(map, prefix + "DefaultTarget.", this.DefaultTarget);
            this.SetParamArrayObj(map, prefix + "Rules.", this.Rules);
        }
    }
}

