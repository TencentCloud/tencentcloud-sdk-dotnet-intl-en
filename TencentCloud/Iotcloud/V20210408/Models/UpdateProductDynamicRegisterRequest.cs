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

namespace TencentCloud.Iotcloud.V20210408.Models
{
    using System.Collections.Generic;

    public class UpdateProductDynamicRegisterRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Product ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductId")]
        public string ProductId{ get; set; }

        /// <summary>
        /// Dynamic registration type. Valid values: 0 - disabled; 1 - pre-create device; 2 - auto-create device.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegisterType")]
        public ulong? RegisterType{ get; set; }

        /// <summary>
        /// Maximum dynamically registered devices
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegisterLimit")]
        public ulong? RegisterLimit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProductId", this.ProductId);
            this.SetParamSimple(map, prefix + "RegisterType", this.RegisterType);
            this.SetParamSimple(map, prefix + "RegisterLimit", this.RegisterLimit);
        }
    }
}

