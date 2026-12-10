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

namespace TencentCloud.Ssm.V20190923.Models
{
    using System.Collections.Generic;

    public class PutSecretValueRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Specifies the name of the secret to which a version is to be added.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretName")]
        public string SecretName{ get; set; }

        /// <summary>
        /// <p>Specifies the version number of the new secret version. This parameter is optional. If not specified, the system generates a UUID v4 and returns it through the response field VersionId.</p><p>Format: Up to 64 bytes, consisting of letters, digits, or a combination of - _ . and starting with a letter or digit.</p><p>Each call that omits VersionId generates a new version. To identify the same version or handle retries, the caller should generate and reuse VersionId. If the version number already exists, ResourceInUse.VersionIdExists is returned.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionId")]
        public string VersionId{ get; set; }

        /// <summary>
        /// <p>Binary secret information, encoded in base64.<br>You must set either SecretBinary or SecretString, but not both.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretBinary")]
        public string SecretBinary{ get; set; }

        /// <summary>
        /// <p>Plaintext of the text secret information (base64 encoding is not required). You must set either SecretBinary or SecretString, but not both.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretString")]
        public string SecretString{ get; set; }

        /// <summary>
        /// <p>Sets a version tag for the new version. Only Stage_Current is supported, and it is case-sensitive. This API supports custom secrets only.</p><p>Input limits: You must specify a non-empty value for either SecretString or SecretBinary, but not both.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionStage")]
        public string VersionStage{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SecretName", this.SecretName);
            this.SetParamSimple(map, prefix + "VersionId", this.VersionId);
            this.SetParamSimple(map, prefix + "SecretBinary", this.SecretBinary);
            this.SetParamSimple(map, prefix + "SecretString", this.SecretString);
            this.SetParamSimple(map, prefix + "VersionStage", this.VersionStage);
        }
    }
}

