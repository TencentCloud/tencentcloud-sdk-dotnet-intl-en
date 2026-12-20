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

    public class DeliveryCondition : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Log filter criteria. The detailed filter criteria are as follows:
        /// <li>EdgeResponseStatusCode: Filter by the status code returned by the EdgeOne node to the client.<br>??Supported operators: equal, great, less, great_equal, less_equal<br>??Value range: any integer greater than or equal to 0</li>
        /// <li>OriginResponseStatusCode: Filter by the origin server response status code.<br>??Supported operators: equal, great, less, great_equal, less_equal<br>??Value range: any integer greater than or equal to -1</li>
        /// <li>SecurityAction: Filter by the final action taken after a request matches a security rule.<br>??Supported operator: equal<br>??Options:<br>?? -: unknown/not matched<br>?? Monitor: Monitor<br>?? JSChallenge: JavaScript Challenge<br>?? Deny: Deny<br>?? Allow: Allow<br>?? BlockIP: IP Block<br>?? Redirect: Redirect<br>?? ReturnCustomPage: Return Custom Page<br>?? ManagedChallenge: Managed Challenge<br>?? Silence: Silence<br>?? LongDelay: Long Delay Response<br>?? ShortDelay: Short Delay Response</li>
        /// <li>SecurityModule: Filter by name of the security module finally handling the request.<br>??Supported operator: equal<br>??Options:<br>?? -: unknown/not matched<br>?? CustomRule: Custom Rules in Web Protection<br>?? RateLimitingCustomRule: Rate Limiting Rules in Web Protection<br>?? ManagedRule: Managed Rules in Web Protection<br>?? L7DDoS: CC Attack Defense in Web Protection<br>?? BotManagement: Bot Basic Management in Bot Management<br>?? BotClientReputation: Client Reputation Analysis in Bot Management<br>?? BotBehaviorAnalysis: Bot Intelligent Analysis in Bot Management<br>?? BotCustomRule: Custom Bot Rules in Bot Management<br>?? BotActiveDetection: Active Detection in Bot Management</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Conditions")]
        public QueryCondition[] Conditions{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Conditions.", this.Conditions);
        }
    }
}

