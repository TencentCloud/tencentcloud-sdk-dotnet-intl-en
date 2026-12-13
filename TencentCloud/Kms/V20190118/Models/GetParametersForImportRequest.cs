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

namespace TencentCloud.Kms.V20190118.Models
{
    using System.Collections.Generic;

    public class GetParametersForImportRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Unique identifier of the CMK. The CMK for which key parameters are obtained must be of the EXTERNAL type, that is, a CMK with Type=2 specified when calling CreateKey.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyId")]
        public string KeyId{ get; set; }

        /// <summary>
        /// <p>Specifies the algorithm for encrypting key material. Currently supported algorithms: RSAES_PKCS1_V1_5, RSAES_OAEP_SHA_1, and RSAES_OAEP_SHA_256</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WrappingAlgorithm")]
        public string WrappingAlgorithm{ get; set; }

        /// <summary>
        /// <p>Specifies the type of the key material to encrypt. Currently, only RSA_2048 is supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WrappingKeySpec")]
        public string WrappingKeySpec{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "KeyId", this.KeyId);
            this.SetParamSimple(map, prefix + "WrappingAlgorithm", this.WrappingAlgorithm);
            this.SetParamSimple(map, prefix + "WrappingKeySpec", this.WrappingKeySpec);
        }
    }
}

