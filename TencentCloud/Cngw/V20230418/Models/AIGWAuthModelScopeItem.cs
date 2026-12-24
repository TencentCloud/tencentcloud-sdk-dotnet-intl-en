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

    public class AIGWAuthModelScopeItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Authorized subject ID, such as consumer group or consumer.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrincipalId")]
        public string PrincipalId{ get; set; }

        /// <summary>
        /// <p>Authorized subject name, such as consumer group or consumer.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrincipalName")]
        public string PrincipalName{ get; set; }

        /// <summary>
        /// <p>Original configuration of model scope.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelScope")]
        public AIGWModelScope ModelScope{ get; set; }

        /// <summary>
        /// <p>List of available model names after MAG expansion and order-preserving deduplication.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EffectiveModelNames")]
        public string[] EffectiveModelNames{ get; set; }

        /// <summary>
        /// <p>Final effective model and provider details.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EffectiveAllowedModels")]
        public AIGWAllowedModel[] EffectiveAllowedModels{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PrincipalId", this.PrincipalId);
            this.SetParamSimple(map, prefix + "PrincipalName", this.PrincipalName);
            this.SetParamObj(map, prefix + "ModelScope.", this.ModelScope);
            this.SetParamArraySimple(map, prefix + "EffectiveModelNames.", this.EffectiveModelNames);
            this.SetParamArrayObj(map, prefix + "EffectiveAllowedModels.", this.EffectiveAllowedModels);
        }
    }
}

