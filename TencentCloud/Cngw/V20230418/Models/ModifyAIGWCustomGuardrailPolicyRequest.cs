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

    public class ModifyAIGWCustomGuardrailPolicyRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Gateway instance ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>Policy ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyId")]
        public string PolicyId{ get; set; }

        /// <summary>
        /// <p>Policy name, 1 to 64 characters in length.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Policy description, up to 200 characters. Pass an empty string to clear it.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Whether to enable the policy.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// <p>Partial update configuration for the review service.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceConfig")]
        public CustomGuardrailServiceConfigPatch ServiceConfig{ get; set; }

        /// <summary>
        /// <p>Partial update configuration for review service authentication.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthConfig")]
        public CustomGuardrailAuthConfigPatch AuthConfig{ get; set; }

        /// <summary>
        /// <p>Partial update configuration for review response determination.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DecisionConfig")]
        public CustomGuardrailDecisionConfigPatch DecisionConfig{ get; set; }

        /// <summary>
        /// <p>Partial update configuration for processing actions.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BehaviorConfig")]
        public CustomGuardrailBehaviorConfigPatch BehaviorConfig{ get; set; }

        /// <summary>
        /// <p>Partial update configuration for filtering and sampling.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterConfig")]
        public CustomGuardrailFilterConfigPatch FilterConfig{ get; set; }

        /// <summary>
        /// <p>Resource binding scope: global or resource. When modifying, pass the new complete scope instead of appending incrementally.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scope")]
        public CustomGuardrailScopeInput Scope{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "PolicyId", this.PolicyId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamObj(map, prefix + "ServiceConfig.", this.ServiceConfig);
            this.SetParamObj(map, prefix + "AuthConfig.", this.AuthConfig);
            this.SetParamObj(map, prefix + "DecisionConfig.", this.DecisionConfig);
            this.SetParamObj(map, prefix + "BehaviorConfig.", this.BehaviorConfig);
            this.SetParamObj(map, prefix + "FilterConfig.", this.FilterConfig);
            this.SetParamObj(map, prefix + "Scope.", this.Scope);
        }
    }
}

