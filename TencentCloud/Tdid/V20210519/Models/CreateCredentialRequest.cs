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

namespace TencentCloud.Tdid.V20210519.Models
{
    using System.Collections.Generic;

    public class CreateCredentialRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// A parameter set. For details, see the example.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FunctionArg")]
        public FunctionArg FunctionArg{ get; set; }

        /// <summary>
        /// A parameter set. For details, see the example.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransactionArg")]
        public TransactionArg TransactionArg{ get; set; }

        /// <summary>
        /// The version.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionCredential")]
        public string VersionCredential{ get; set; }

        /// <summary>
        /// Whether the credential is unsigned.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnSigned")]
        public bool? UnSigned{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "FunctionArg.", this.FunctionArg);
            this.SetParamObj(map, prefix + "TransactionArg.", this.TransactionArg);
            this.SetParamSimple(map, prefix + "VersionCredential", this.VersionCredential);
            this.SetParamSimple(map, prefix + "UnSigned", this.UnSigned);
        }
    }
}

