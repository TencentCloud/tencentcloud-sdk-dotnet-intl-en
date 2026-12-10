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

namespace TencentCloud.Tbaas.V20180416.Models
{
    using System.Collections.Generic;

    public class InvokeFabricChaincodeRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Cluster ID, which can be obtained from the blockchain cluster details.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// Channel ID, which can be obtained from the channel list or channel detail.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelId")]
        public string ChannelId{ get; set; }

        /// <summary>
        /// Contract name. it can be obtained from the contract list or contract details.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChaincodeName")]
        public string ChaincodeName{ get; set; }

        /// <summary>
        /// Contract method.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FuncName")]
        public string FuncName{ get; set; }

        /// <summary>
        /// Contract method input parameter.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FuncParam")]
        public string[] FuncParam{ get; set; }

        /// <summary>
        /// Whether to execute asynchronously. if so, use the transaction TxID in the return value to query the execution result.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WithAsyncResult")]
        public bool? WithAsyncResult{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "ChannelId", this.ChannelId);
            this.SetParamSimple(map, prefix + "ChaincodeName", this.ChaincodeName);
            this.SetParamSimple(map, prefix + "FuncName", this.FuncName);
            this.SetParamArraySimple(map, prefix + "FuncParam.", this.FuncParam);
            this.SetParamSimple(map, prefix + "WithAsyncResult", this.WithAsyncResult);
        }
    }
}

