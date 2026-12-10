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

namespace TencentCloud.Rce.V20260130.Models
{
    using System.Collections.Generic;

    public class WithdrawEvent : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>The amount of the withdraw</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Amount")]
        public Amount Amount{ get; set; }

        /// <summary>
        /// <p>The method of the withdraw</p><p>Enumeration value:</p><ul><li>card: bank card</li><li>wallet: digital wallet</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Method")]
        public string Method{ get; set; }

        /// <summary>
        /// <p>The detail information of the card withdrawn to.Required while the withdraw method is card</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Card")]
        public Card Card{ get; set; }

        /// <summary>
        /// <p>The detail information of the wallet withdrawn to.Required while the withdraw method is wallet</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Wallet")]
        public Wallet Wallet{ get; set; }

        /// <summary>
        /// <p>Withdraw result</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Result")]
        public Result Result{ get; set; }

        /// <summary>
        /// <p>The custom parameters agreed with RCE. An array of objects in K:V format. e.g.[{"Key": "ApproverName", "Value": "bob"},{"Key":"ApproverPhone","Value": "+86131****5678"}]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cust")]
        public Cust[] Cust{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Amount.", this.Amount);
            this.SetParamSimple(map, prefix + "Method", this.Method);
            this.SetParamObj(map, prefix + "Card.", this.Card);
            this.SetParamObj(map, prefix + "Wallet.", this.Wallet);
            this.SetParamObj(map, prefix + "Result.", this.Result);
            this.SetParamArrayObj(map, prefix + "Cust.", this.Cust);
        }
    }
}

