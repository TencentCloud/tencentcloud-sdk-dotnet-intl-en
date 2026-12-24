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

    public class DeleteAIGWCustomGuardrailPolicyResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Whether plugin projection cleanup is completed and the policy is deleted. If false, the policy is retained for retry, and FailedResources should be checked.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Success")]
        public bool? Success{ get; set; }

        /// <summary>
        /// <p>Business resources that failed projection cleanup.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedResources")]
        public CustomGuardrailSyncFailure[] FailedResources{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Success", this.Success);
            this.SetParamArrayObj(map, prefix + "FailedResources.", this.FailedResources);
        }
    }
}

