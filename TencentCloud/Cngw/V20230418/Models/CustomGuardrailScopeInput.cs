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

    public class CustomGuardrailScopeInput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Binding method: resource explicitly specifies the business resource; global covers the currently supported business resources in the gateway, is associated by the platform to its Kong Route, and coordinates binding as supported resources change. It does not create an independent Kong global plugin. The same Route cannot be occupied by multiple custom guardrail policies at the same time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindType")]
        public string BindType{ get; set; }

        /// <summary>
        /// <p>Required when BindType=resource. 1 to 200 resources. The ResourceType/ResourceId combination must not be duplicated. When BindType=global, do not specify resources or pass []. When Scope is passed in Modify, the entire scope is replaced, not incrementally appended. Dify/Custom Agent and Legacy SSE MCP are not included for now.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resources")]
        public CustomGuardrailResourceRefInput[] Resources{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BindType", this.BindType);
            this.SetParamArrayObj(map, prefix + "Resources.", this.Resources);
        }
    }
}

