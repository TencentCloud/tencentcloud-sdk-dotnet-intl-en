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

    public class ProductProperties : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Product description
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductDescription")]
        public string ProductDescription{ get; set; }

        /// <summary>
        /// Authentication type. `1` (default): certificate; `2`: signature
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptionType")]
        public string EncryptionType{ get; set; }

        /// <summary>
        /// Product region. Valid value: `gz` (Guangzhou)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// Product type. Valid values:
        /// `0` (default): general; `2`: NB-IoT; `3`: LoRa gateway; `4`: LoRa; `5`: general gateway
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductType")]
        public ulong? ProductType{ get; set; }

        /// <summary>
        /// Data format. Valid values: `json` (default), `custom`
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Format")]
        public string Format{ get; set; }

        /// <summary>
        /// Platform of the product. Default value: `0`
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Platform")]
        public string Platform{ get; set; }

        /// <summary>
        /// AppEUI at the LoRa product operator, required only for LoRa products
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Appeui")]
        public string Appeui{ get; set; }

        /// <summary>
        /// ID of the Thing Specification Language (TSL) model bound to the product. `-1` means no models are bound.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelId")]
        public string ModelId{ get; set; }

        /// <summary>
        /// Name of the TSL model bound to the product
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// Product key, which is specific to suite products
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductKey")]
        public string ProductKey{ get; set; }

        /// <summary>
        /// Dynamic registration type. `0`: disable; `1`: preset device names; `2`: generate device names dynamically
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegisterType")]
        public ulong? RegisterType{ get; set; }

        /// <summary>
        /// Dynamic registration product key
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductSecret")]
        public string ProductSecret{ get; set; }

        /// <summary>
        /// The maximum number of devices that can be dynamically created when `RegisterType` is set to `2`
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegisterLimit")]
        public ulong? RegisterLimit{ get; set; }

        /// <summary>
        /// Original product ID of a transferred product. This parameter is empty for products that are not transferred.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginProductId")]
        public string OriginProductId{ get; set; }

        /// <summary>
        /// Private CA certificate name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateCAName")]
        public string PrivateCAName{ get; set; }

        /// <summary>
        /// Original user ID of a transferred product. This parameter is empty for products that are not transferred.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginUserId")]
        public ulong? OriginUserId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProductDescription", this.ProductDescription);
            this.SetParamSimple(map, prefix + "EncryptionType", this.EncryptionType);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "ProductType", this.ProductType);
            this.SetParamSimple(map, prefix + "Format", this.Format);
            this.SetParamSimple(map, prefix + "Platform", this.Platform);
            this.SetParamSimple(map, prefix + "Appeui", this.Appeui);
            this.SetParamSimple(map, prefix + "ModelId", this.ModelId);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "ProductKey", this.ProductKey);
            this.SetParamSimple(map, prefix + "RegisterType", this.RegisterType);
            this.SetParamSimple(map, prefix + "ProductSecret", this.ProductSecret);
            this.SetParamSimple(map, prefix + "RegisterLimit", this.RegisterLimit);
            this.SetParamSimple(map, prefix + "OriginProductId", this.OriginProductId);
            this.SetParamSimple(map, prefix + "PrivateCAName", this.PrivateCAName);
            this.SetParamSimple(map, prefix + "OriginUserId", this.OriginUserId);
        }
    }
}

