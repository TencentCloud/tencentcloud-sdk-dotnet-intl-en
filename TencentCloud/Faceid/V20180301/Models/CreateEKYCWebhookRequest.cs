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

namespace TencentCloud.Faceid.V20180301.Models
{
    using System.Collections.Generic;

    public class CreateEKYCWebhookRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Webhook name displayed in the console. It can contain up to 50 characters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebhookName")]
        public string WebhookName{ get; set; }

        /// <summary>
        /// <p>Callback URL. It must use the HTTPS protocol and can contain up to 256 characters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebhookURL")]
        public string WebhookURL{ get; set; }

        /// <summary>
        /// <p>Business scenario. If not specified, the default value is AML_SCREENING_RESULT_CHANGE. For valid values, see the following enums.</p><p>Valid values:</p><ul><li>AML_SCREENING_RESULT_CHANGE: AML anti-money laundering screening result change notification (default value)    </li><li>NONDOC_VERIFICATION_RESULT: NonDoc verification result notification</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scene")]
        public string Scene{ get; set; }

        /// <summary>
        /// <p>Callback signature key. It can contain up to 128 characters. It is used for HMAC-SHA256 signature verification of subsequent callback messages. If not specified, signature verification is not enabled. We recommend using OpenSSL random bytes to generate the key. Recommended command: openssl rand -base64 32</p><blockquote><p>We use the <code>SignatureKey</code> you configured to calculate an HMAC-SHA256 signature over "timestamp (<code>X-Webhook-Timestamp</code>) + <code>.</code> + request body". The result is placed in the request header <code>X-Webhook-Signature</code> in hexadecimal format. The message itself is not encrypted and is transmitted over HTTPS. Use the same key to recalculate and compare the signature using the same rules to confirm that the notification source is trustworthy and the content has not been tampered with.</p></blockquote>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SignatureKey")]
        public string SignatureKey{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WebhookName", this.WebhookName);
            this.SetParamSimple(map, prefix + "WebhookURL", this.WebhookURL);
            this.SetParamSimple(map, prefix + "Scene", this.Scene);
            this.SetParamSimple(map, prefix + "SignatureKey", this.SignatureKey);
        }
    }
}

