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

    public class CloudNativeAPIGatewayLLMModelParamCheckInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// List of allowed models.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowModelList")]
        public string[] AllowModelList{ get; set; }

        /// <summary>
        /// Handling policy when the model parameter validation fails. Options: Return404 (returns 404) and FallBackToDefaultModel (downgrades to the default model).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelValidationFailureStrategy")]
        public string ModelValidationFailureStrategy{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "AllowModelList.", this.AllowModelList);
            this.SetParamSimple(map, prefix + "ModelValidationFailureStrategy", this.ModelValidationFailureStrategy);
        }
    }
}

