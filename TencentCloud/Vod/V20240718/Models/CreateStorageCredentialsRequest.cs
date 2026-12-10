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

namespace TencentCloud.Vod.V20240718.Models
{
    using System.Collections.Generic;

    public class CreateStorageCredentialsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p><b>VOD pro edition <a href="/document/product/266/14574?from_cn_redirect=1">application</a> ID.</b></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubAppId")]
        public ulong? SubAppId{ get; set; }

        /// <summary>
        /// <p>After assembling the policy according to the syntax below, serialize it into a string, then URL Encode it, and use the result as the Policy field input parameter. The server will URL Decode this field and grant temporary access credential permissions according to the parsed policy. Please pass in the parameters according to standards.<br>Note:<br>1. For policy syntax, refer to <a href="/document/product/598/10603">Access Management Policy</a>.<br>2. The policy cannot contain the principal element.<br>3. The action element of the policy only supports: <li>name/vod:PutObject;</li><li>name/vod:ListParts;</li><li>name/vod:PostObject;</li><li>name/vod:InitiateMultipartUpload;</li><li>name/vod:UploadPart;</li><li>name/vod:CompleteMultipartUpload;</li><li>name/vod:AbortMultipartUpload;</li><li>name/vod:ListMultipartUploads;</li>4. The resource element of the policy is filled in the format: <code>qcs::vod:[storage region]:uid/[account AppID]:prefix//[VOD application ID]/[bucket ID]/[storage path]</code>, where the storage region, account AppID, VOD application ID, bucket ID, and storage path should be filled in as needed. Other content cannot be modified. For example: <code>qcs:ap-chongqing:vod::uid/1231456789:prefix//1234567890/2ceds3ew323w3mu/file_path</code>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Policy")]
        public string Policy{ get; set; }

        /// <summary>
        /// <p>Specify the validity period of the temporary certificate. Unit: seconds.<br>Default: 1800 seconds. Maximum: 129600 seconds.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DurationSeconds")]
        public ulong? DurationSeconds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SubAppId", this.SubAppId);
            this.SetParamSimple(map, prefix + "Policy", this.Policy);
            this.SetParamSimple(map, prefix + "DurationSeconds", this.DurationSeconds);
        }
    }
}

