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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class OriginACLEntity : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Instance type. Valid values:
        /// - l7: layer-7 accelerated domain;
        /// - l4: layer-4 proxy instance.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Instance details. Valid values:
        /// - When Type = l7, enter the layer-7 accelerated domain;
        /// - When Type = l4, enter the layer-4 proxy instance ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Instances")]
        public string[] Instances{ get; set; }

        /// <summary>
        /// Operation mode. Valid values:
        /// <li>enable: enable;</li>
        /// <li>disable: disable.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperationMode")]
        public string OperationMode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamArraySimple(map, prefix + "Instances.", this.Instances);
            this.SetParamSimple(map, prefix + "OperationMode", this.OperationMode);
        }
    }
}

