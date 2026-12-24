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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class ModifyAgentRunModePolicyRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Member id of the organization account</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

        /// <summary>
        /// <p>Custom runtime parameters. If omitted, no update is performed.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomPolicy")]
        public CsipRunModeCustomPolicyInput CustomPolicy{ get; set; }

        /// <summary>
        /// <p>ID of the instance to add to security-first machines</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddAdvanceModeInstanceIDs")]
        public string[] AddAdvanceModeInstanceIDs{ get; set; }

        /// <summary>
        /// <p>ID of the instance to remove from security-first machines</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DelAdvanceModeInstanceIDs")]
        public string[] DelAdvanceModeInstanceIDs{ get; set; }

        /// <summary>
        /// <p>ID of the instance to add to custom machines</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddCustomModeInstanceIDs")]
        public string[] AddCustomModeInstanceIDs{ get; set; }

        /// <summary>
        /// <p>ID of the instance to remove from custom machines</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DelCustomModeInstanceIDs")]
        public string[] DelCustomModeInstanceIDs{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamObj(map, prefix + "CustomPolicy.", this.CustomPolicy);
            this.SetParamArraySimple(map, prefix + "AddAdvanceModeInstanceIDs.", this.AddAdvanceModeInstanceIDs);
            this.SetParamArraySimple(map, prefix + "DelAdvanceModeInstanceIDs.", this.DelAdvanceModeInstanceIDs);
            this.SetParamArraySimple(map, prefix + "AddCustomModeInstanceIDs.", this.AddCustomModeInstanceIDs);
            this.SetParamArraySimple(map, prefix + "DelCustomModeInstanceIDs.", this.DelCustomModeInstanceIDs);
        }
    }
}

