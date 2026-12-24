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

    public class CreateAIGWCustomGuardrailPolicyRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Gateway instance ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>Policy name, unique within the same gateway, 1 to 64 characters in length.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Review service configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceConfig")]
        public CustomGuardrailServiceConfigInput ServiceConfig{ get; set; }

        /// <summary>
        /// <p>Review response determination configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DecisionConfig")]
        public CustomGuardrailDecisionConfigInput DecisionConfig{ get; set; }

        /// <summary>
        /// <p>Resource binding scope: global or resource. When modifying, pass the new complete scope instead of appending incrementally.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scope")]
        public CustomGuardrailScopeInput Scope{ get; set; }

        /// <summary>
        /// <p>Required. The authentication type must be explicitly selected. For no authentication, enter {"AuthType":"none"}.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthConfig")]
        public CustomGuardrailAuthConfigInput AuthConfig{ get; set; }

        /// <summary>
        /// <p>Required. Direction, HandleAction, TimeoutMs, and FailureMode must all be explicitly specified.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BehaviorConfig")]
        public CustomGuardrailBehaviorConfigInput BehaviorConfig{ get; set; }

        /// <summary>
        /// <p>Policy description, up to 200 characters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Whether to enable the policy. Default value: true.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// <p>Filtering and sampling configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterConfig")]
        public CustomGuardrailFilterConfigInput FilterConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamObj(map, prefix + "ServiceConfig.", this.ServiceConfig);
            this.SetParamObj(map, prefix + "DecisionConfig.", this.DecisionConfig);
            this.SetParamObj(map, prefix + "Scope.", this.Scope);
            this.SetParamObj(map, prefix + "AuthConfig.", this.AuthConfig);
            this.SetParamObj(map, prefix + "BehaviorConfig.", this.BehaviorConfig);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamObj(map, prefix + "FilterConfig.", this.FilterConfig);
        }
    }
}

